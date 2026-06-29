# 02 - Laboratorio

## Objetivo del entorno

El laboratorio compara dos implementaciones de una API protegida con JWT:

- Una API vulnerable que valida de forma debil.
- Una API segura que valida criptograficamente el token.

El objetivo es observar una escalada de privilegios simulada y demostrar como una validacion correcta bloquea el mismo intento.

## Componentes

| Componente | Ruta | Responsabilidad |
| --- | --- | --- |
| VulnerableJwtApi | `src/VulnerableJwtApi` | Emite JWT y valida claims sin comprobar firma |
| SecureJwtApi | `src/SecureJwtApi` | Emite JWT y valida firma, issuer, audience y expiracion |
| jwt-token-manipulator | `tools/jwt-token-manipulator` | Decodifica y manipula el claim `role` |
| Tests | `tests/` | Evidencian el comportamiento vulnerable y seguro |
| Diagramas | `diagrams/` | Representan los flujos de ataque y mitigacion |

## Usuarios de laboratorio

| Usuario | Password | Rol emitido |
| --- | --- | --- |
| `user` | `password` | `user` |
| `admin` | `admin123` | `admin` |

## Endpoints

| Endpoint | Metodo | Descripcion |
| --- | --- | --- |
| `/login` | POST | Devuelve JWT si las credenciales son validas |
| `/profile` | GET | Devuelve informacion del usuario autenticado |
| `/admin` | GET | Requiere rol `admin` |

## Puertos

| API | URL |
| --- | --- |
| Vulnerable | `http://localhost:5001` |
| Segura | `http://localhost:5002` |

## Flujo normal

1. El usuario envia credenciales a `/login`.
2. La API emite un JWT firmado con `role=user`.
3. El usuario envia el token en `Authorization: Bearer`.
4. La API permite `/profile`.
5. La API deniega `/admin` si el rol no es `admin`.

## Flujo vulnerable

1. El usuario obtiene un token legitimo.
2. Decodifica el payload.
3. Cambia `role=user` por `role=admin`.
4. Conserva la firma original, que ya no es valida.
5. La API vulnerable no verifica la firma.
6. La API vulnerable concede acceso administrativo.

## Flujo seguro

1. El usuario envia el token manipulado.
2. La API recalcula la firma sobre header y payload.
3. La firma calculada no coincide con la firma recibida.
4. La API devuelve `401 Unauthorized`.

## Ejecucion

Con Docker:

```bash
docker compose up --build
```

Sin Docker:

```bash
dotnet run --project src/VulnerableJwtApi --urls http://localhost:5001
dotnet run --project src/SecureJwtApi --urls http://localhost:5002
```
