# 03 - Fases del ataque simulado

## 1. Reconocimiento

El atacante simulado identifica que la API utiliza JWT para representar identidad y rol. El endpoint `/login` devuelve un token que se usa posteriormente para acceder a `/profile` y `/admin`.

En un escenario real, esta fase podria incluir revision de respuestas HTTP, cabeceras, documentacion publica o comportamiento de la aplicacion. En este laboratorio solo se observan endpoints locales.

## 2. Obtencion del token

Se realiza login como usuario normal:

```bash
curl -X POST http://localhost:5001/login \
  -H "Content-Type: application/json" \
  -d "{\"username\":\"user\",\"password\":\"password\"}"
```

La respuesta contiene un JWT con `role=user`.

## 3. Decodificacion

La herramienta local decodifica header y payload:

```bash
dotnet run --project tools/jwt-token-manipulator -- "<jwt>"
```

Esta accion no rompe ningun control criptografico. Cualquier JWT puede decodificarse si no esta cifrado. La proteccion real esta en la firma.

## 4. Manipulacion de claims

El claim `role` se modifica de `user` a `admin`:

```bash
dotnet run --project tools/jwt-token-manipulator -- "<jwt>" --role admin --raw
```

La firma original se conserva. Por tanto, el token queda criptograficamente invalido.

## 5. Reutilizacion del token

El token manipulado se envia al endpoint administrativo:

```bash
curl -i http://localhost:5001/admin \
  -H "Authorization: Bearer <token_manipulado>"
```

## 6. Escalada de privilegios simulada

La API vulnerable concede acceso porque lee `role=admin` desde el payload y no verifica la firma.

Este comportamiento representa una escalada vertical de privilegios: una identidad con permisos de usuario obtiene permisos administrativos sin credenciales de administrador.

## 7. Control con API segura

El mismo token manipulado se envia a la API segura:

```bash
curl -i http://localhost:5002/admin \
  -H "Authorization: Bearer <token_manipulado>"
```

La API segura devuelve `401 Unauthorized` porque la firma no coincide con el contenido manipulado.

## Cadena causal

| Fase | Decision insegura | Resultado |
| --- | --- | --- |
| Decodificacion | Tratar Base64Url como validacion | Claims no confiables |
| Autorizacion | Usar `role` antes de validar firma | Escalada simulada |
| Auditoria | No diferenciar firma invalida de token valido | Baja visibilidad |
| Mitigacion | Verificar criptograficamente el token | Ataque bloqueado |
