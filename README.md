# Validacion debil de JWT: manipulacion de claims para escalada de privilegios

## 1. Titulo del proyecto

**DevSecOps M10 - Ingenieria de la Identidad: Validacion debil de JWT**

Este repositorio contiene un laboratorio local, controlado y educativo para estudiar una implementacion vulnerable de JSON Web Token (JWT) y compararla con una implementacion corregida.

## 2. Contexto academico

El proyecto forma parte de una tarea academica del Master en Desarrollo Seguro DevSecOps, Modulo 10: Ingenieria de la Identidad. El foco del trabajo es analizar como una decision incorrecta en la validacion de tokens puede romper el modelo de autorizacion de una API.

La practica no persigue atacar sistemas reales. Todo el codigo se ejecuta en local, con usuarios ficticios, claves de laboratorio y endpoints diseñados exclusivamente para la demostracion.

## 3. Objetivo

El objetivo es investigar, reproducir y documentar un ataque simulado en el que una API vulnerable confia en el payload de un JWT sin verificar correctamente su firma. Como resultado, un usuario autenticado con rol `user` puede modificar el claim `role` a `admin` y obtener acceso indebido al endpoint administrativo.

El laboratorio tambien incluye una API segura que rechaza el mismo token manipulado al validar firma, algoritmo, issuer, audience y expiracion.

## 4. Ataque seleccionado

**Validacion debil de JWT: manipulacion de claims para escalada de privilegios.**

La idea central es sencilla: un JWT esta codificado, no cifrado. Si una API solo decodifica el payload y confia en sus claims sin validar la firma, un atacante puede cambiar valores como `role`, `sub` o `aud` y conseguir decisiones de autorizacion incorrectas.

## 5. Descripcion breve de JWT

Un JWT se compone de tres partes separadas por puntos:

```text
header.payload.signature
```

| Parte | Funcion | Ejemplo de contenido |
| --- | --- | --- |
| Header | Declara tipo de token y algoritmo | `{"alg":"HS256","typ":"JWT"}` |
| Payload | Contiene claims de identidad y autorizacion | `sub`, `role`, `iss`, `aud`, `exp` |
| Signature | Protege integridad de header y payload | HMAC o firma asimetrica |

El payload puede leerse sin clave. La seguridad depende de verificar criptograficamente que el token fue emitido por una entidad confiable y que sus claims siguen siendo validos.

## 6. Descripcion de la vulnerabilidad

La API vulnerable contiene un validador llamado `InsecureTokenValidator`. Este validador:

- Decodifica header y payload.
- Comprueba que el token tenga tres partes.
- Lee el claim `role`.
- No verifica la firma.
- No comprueba que el payload corresponda al contenido firmado.

Por tanto, un token firmado originalmente con `role=user` puede convertirse en un token con `role=admin` modificando solo el payload. La firma queda invalida, pero la API vulnerable no lo detecta.

## 7. Arquitectura del laboratorio

| Componente | Ruta | Puerto | Proposito |
| --- | --- | --- | --- |
| API vulnerable | `src/VulnerableJwtApi` | `http://localhost:5001` | Simula validacion debil de JWT |
| API segura | `src/SecureJwtApi` | `http://localhost:5002` | Implementa validacion fuerte de JWT |
| Herramienta local | `tools/jwt-token-manipulator` | N/A | Decodifica y manipula el claim `role` |
| Tests | `tests/` | N/A | Evidencian aceptacion/rechazo del token manipulado |
| Documentacion | `docs/` | N/A | Explica protocolo, ataque, impacto, deteccion y mitigacion |

Ambas APIs usan la misma configuracion JWT local para aislar la variable de estudio: la diferencia no es la clave ni el emisor, sino la validacion aplicada.

## 8. Requisitos previos

- .NET SDK 10.0 o superior compatible con `net10.0`.
- Docker Desktop o Docker Engine con Docker Compose, si se usa ejecucion con contenedores.
- `curl` para reproducir las peticiones HTTP.
- Opcional: PowerShell, Git Bash o una terminal compatible con variables de entorno.

## 9. Instalacion

Desde la carpeta padre:

```bash
cd devsecops-m10-jwt-identity-attack
dotnet restore
dotnet build
```

No se utilizan dependencias JWT externas en las APIs. La firma y validacion HMAC se implementan con librerias estandar de .NET para que el laboratorio sea transparente.

## 10. Ejecucion con Docker

```bash
docker compose up --build
```

Servicios expuestos:

- API vulnerable: `http://localhost:5001`
- API segura: `http://localhost:5002`

Para detener el laboratorio:

```bash
docker compose down
```

## 11. Ejecucion sin Docker

Terminal 1:

```bash
dotnet run --project src/VulnerableJwtApi --urls http://localhost:5001
```

Terminal 2:

```bash
dotnet run --project src/SecureJwtApi --urls http://localhost:5002
```

La herramienta de manipulacion se ejecuta bajo demanda:

```bash
dotnet run --project tools/jwt-token-manipulator -- "<jwt>" --role admin
```

## 12. Fases del ataque

1. Reconocimiento del flujo de autenticacion.
2. Login como usuario normal.
3. Obtencion de un JWT legitimo con `role=user`.
4. Decodificacion local del token.
5. Manipulacion del claim `role` a `admin`.
6. Reutilizacion del token manipulado.
7. Escalada de privilegios simulada en la API vulnerable.
8. Rechazo del mismo token en la API segura.

## 13. Comandos paso a paso

### 13.1 Login como usuario normal en la API vulnerable

```bash
curl -X POST http://localhost:5001/login \
  -H "Content-Type: application/json" \
  -d "{\"username\":\"user\",\"password\":\"password\"}"
```

Copiar el valor de `accessToken` devuelto y guardarlo en una variable:

```bash
TOKEN="<pegar_accessToken>"
```

En PowerShell:

```powershell
$login = Invoke-RestMethod -Method Post -Uri "http://localhost:5001/login" -ContentType "application/json" -Body '{"username":"user","password":"password"}'
$token = $login.accessToken
```

### 13.2 Acceso a `/profile` con token legitimo

```bash
curl -i http://localhost:5001/profile \
  -H "Authorization: Bearer $TOKEN"
```

Resultado esperado: `200 OK` con informacion del usuario y `role=user`.

### 13.3 Acceso fallido a `/admin` con token legitimo de usuario

```bash
curl -i http://localhost:5001/admin \
  -H "Authorization: Bearer $TOKEN"
```

Resultado esperado: `403 Forbidden`, porque el token legitimo contiene `role=user`.

### 13.4 Manipulacion del token

Modo explicativo:

```bash
dotnet run --project tools/jwt-token-manipulator -- "$TOKEN" --role admin
```

Modo para obtener solo el token manipulado:

```bash
TAMPERED_TOKEN=$(dotnet run --project tools/jwt-token-manipulator -- "$TOKEN" --role admin --raw)
```

En PowerShell:

```powershell
$tamperedToken = dotnet run --project tools/jwt-token-manipulator -- $token --role admin --raw
```

La herramienta conserva la firma original. Por tanto, el token resultante no tiene una firma valida.

### 13.5 Acceso indebido a `/admin` en la API vulnerable

```bash
curl -i http://localhost:5001/admin \
  -H "Authorization: Bearer $TAMPERED_TOKEN"
```

Resultado esperado: `200 OK`. Este es el comportamiento vulnerable.

### 13.6 Rechazo del mismo token manipulado en la API segura

```bash
curl -i http://localhost:5002/admin \
  -H "Authorization: Bearer $TAMPERED_TOKEN"
```

Resultado esperado: `401 Unauthorized`, con un mensaje indicando firma JWT no valida.

## 14. Resultado observado en la API vulnerable

La API vulnerable acepta el token manipulado porque basa la autorizacion en el claim `role` decodificado. No calcula de nuevo la firma ni compara el resultado con la firma incluida en el token.

| Prueba | Resultado esperado |
| --- | --- |
| `/profile` con token de usuario | `200 OK` |
| `/admin` con token de usuario sin manipular | `403 Forbidden` |
| `/admin` con token manipulado a `role=admin` | `200 OK` indebido |

## 15. Resultado observado en la API segura

La API segura rechaza el token manipulado porque el payload ya no coincide con la firma original.

| Validacion | Comportamiento seguro |
| --- | --- |
| Algoritmo | Solo acepta `HS256` |
| Firma | Recalcula HMAC y compara en tiempo constante |
| Issuer | Debe coincidir con `DevSecOps.M10.Identity.Lab` |
| Audience | Debe coincidir con `DevSecOps.M10.LocalApis` |
| Expiracion | Requiere `exp` futuro |
| Rol | Solo se evalua despues de validar el token |

## 16. Impacto

Una validacion debil de JWT puede provocar:

- Escalada de privilegios horizontal o vertical.
- Acceso a datos administrativos.
- Ejecucion de operaciones no autorizadas.
- Incumplimiento de controles de auditoria.
- Perdida de confianza en el sistema de identidad.
- Riesgo regulatorio si se exponen datos personales o financieros.

## 17. Deteccion

Indicadores relevantes:

- Tokens con firma invalida que llegan a endpoints protegidos.
- Cambios bruscos de rol para un mismo sujeto.
- Accesos administrativos desde cuentas sin historial administrativo.
- Repeticion de tokens con payloads distintos y misma firma.
- Aumentos de respuestas `401`, `403` o combinaciones inusuales de `sub`, `role`, `iss` y `aud`.

En un SIEM se podrian correlacionar eventos de autenticacion, fallos de validacion JWT, endpoint invocado, direccion IP, usuario, rol reclamado y resultado de autorizacion.

## 18. Mitigacion

Medidas principales:

- Validar siempre la firma antes de confiar en claims.
- Restringir algoritmos permitidos y rechazar `none`.
- Validar `issuer`, `audience`, `exp`, `nbf` e idealmente `iat`.
- Usar claves robustas y rotacion planificada.
- Mantener separacion entre autenticacion y autorizacion.
- Aplicar minimo privilegio.
- Registrar fallos de validacion sin exponer secretos.
- Cubrir la validacion con tests automatizados.
- Revisar dependencias y configuracion de identidad en CI/CD.

## 19. Relacion con DevSecOps

El caso conecta con DevSecOps porque convierte un defecto de identidad en controles verificables:

| Practica DevSecOps | Aplicacion en el laboratorio |
| --- | --- |
| Security by design | Definir claims confiables y validacion obligatoria |
| Shift left | Tests que detectan aceptacion de tokens manipulados |
| CI/CD seguro | Bloquear builds si fallan pruebas de autenticacion/autorizacion |
| Observabilidad | Registrar validaciones fallidas y accesos anómalos |
| Gestion de secretos | Separar claves por entorno y rotarlas |
| Respuesta a incidentes | Identificar abuso de tokens y revocar credenciales |

## 20. Conclusiones

El laboratorio demuestra que un JWT no debe tratarse como una fuente confiable solo porque tenga formato correcto. El payload es legible y modificable por cualquiera. La integridad depende de verificar la firma y de aplicar validaciones estrictas sobre los claims de contexto.

La diferencia entre ambas APIs es intencionada y observable: la API vulnerable autoriza en base a claims no verificados; la API segura solo toma decisiones de autorizacion despues de validar criptograficamente el token.

## 21. Referencias

- [OWASP JSON Web Token Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/JSON_Web_Token_for_Java_Cheat_Sheet.html).
- [OWASP API Security Top 10 2023](https://owasp.org/API-Security/editions/2023/en/0x00-header/).
- [RFC 7519: JSON Web Token (JWT)](https://www.rfc-editor.org/rfc/rfc7519).
- [RFC 8725: JSON Web Token Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725).
- [OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html).
- [RFC 9700: Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700.html).
- [Microsoft Learn: ASP.NET Core authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/).

## Tests automatizados

```bash
dotnet test
```

Los tests incluidos verifican:

- La API vulnerable acepta un token cuyo claim `role` fue modificado a `admin` sin re-firmar.
- La API segura rechaza el mismo tipo de token por firma invalida.
