# Capturas recomendadas

Este documento enumera las evidencias visuales que se recomienda incorporar manualmente a la entrega final.

| Numero | Captura | Evidencia esperada |
| --- | --- | --- |
| 1 | `docker compose up --build` | Contenedores de API vulnerable y segura levantados |
| 2 | Login en API vulnerable | Respuesta `200 OK` con `accessToken` y `role=user` |
| 3 | Acceso a `/profile` | Perfil devuelto con usuario `user` |
| 4 | Acceso a `/admin` con token original | Respuesta `403 Forbidden` |
| 5 | Ejecucion de `jwt-token-manipulator` | Header, payload y cambio de `role=user` a `role=admin` |
| 6 | Acceso a `/admin` vulnerable con token manipulado | Respuesta `200 OK` indebida |
| 7 | Acceso a `/admin` segura con token manipulado | Respuesta `401 Unauthorized` por firma invalida |
| 8 | Ejecucion de `dotnet test` | Tests superados en proyectos vulnerable y seguro |
| 9 | Diagrama `jwt-attack-flow.mmd` renderizado | Flujo de ataque completo |
| 10 | Diagrama `secure-jwt-flow.mmd` renderizado | Flujo de validacion segura |

## Recomendaciones de presentacion

- Ocultar o recortar tokens completos si el documento se publica fuera del entorno academico.
- Mantener visibles codigos HTTP, endpoint invocado y mensaje principal.
- Anotar brevemente cada captura con el objetivo de la prueba.
- Incluir fecha y contexto de ejecucion local.

## Orden sugerido

1. Arquitectura del laboratorio.
2. Ejecucion de contenedores.
3. Login y token legitimo.
4. Fallo esperado con rol insuficiente.
5. Manipulacion controlada.
6. Exito indebido en API vulnerable.
7. Rechazo en API segura.
8. Tests automatizados como evidencia tecnica.
