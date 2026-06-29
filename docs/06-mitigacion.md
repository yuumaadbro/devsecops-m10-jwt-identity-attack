# 06 - Mitigacion

## Validacion fuerte de JWT

Una API debe validar el token antes de usar cualquier claim para tomar decisiones. La validacion minima incluye:

- Estructura correcta.
- Algoritmo permitido.
- Firma valida.
- Issuer esperado.
- Audience esperada.
- Expiracion vigente.
- Not-before no futuro.
- Claims obligatorios presentes.

## Algoritmos permitidos

La aplicacion no debe aceptar el algoritmo indicado por el token como unica fuente de verdad. Debe existir una configuracion del servidor que limite los algoritmos permitidos.

Medidas:

- Rechazar `none`.
- Evitar confusion entre algoritmos simetricos y asimetricos.
- No reutilizar claves de distintos tipos.
- Documentar el algoritmo esperado por servicio.

## Expiracion y rotacion

Buenas practicas:

- Tokens de acceso de vida corta.
- Refresh tokens gestionados con mayor control.
- Rotacion periodica de claves.
- Procedimiento de revocacion ante incidente.
- Separacion de claves por entorno.

## Minimos privilegios

Los claims de rol no deben representar permisos excesivos. Es preferible:

- Usar permisos especificos cuando aplique.
- Validar autorizacion en servidor.
- Evitar que un unico claim `admin` habilite todas las operaciones.
- Revisar asignaciones de rol periodicamente.

## Revision de librerias

En sistemas productivos debe preferirse una libreria madura y mantenida para validacion JWT. La implementacion manual de este laboratorio es didactica y busca mostrar el mecanismo, no reemplazar librerias especializadas.

Controles recomendados:

- Revisar CVE de librerias de identidad.
- Fijar versiones y actualizar de forma controlada.
- Analizar configuracion por entorno.
- Evitar ejemplos inseguros copiados a produccion.

## Pruebas automatizadas

Los tests deben cubrir:

- Token con firma valida y rol permitido.
- Token con payload manipulado.
- Token expirado.
- Token con issuer incorrecto.
- Token con audience incorrecta.
- Token con algoritmo no permitido.
- Token sin claims obligatorios.

En este repositorio se incluyen dos tests minimos que demuestran la diferencia principal:

- La API vulnerable acepta un token manipulado.
- La API segura lo rechaza.

## Integracion DevSecOps

La mitigacion debe formar parte del ciclo de entrega:

| Fase | Control |
| --- | --- |
| Desarrollo | Reglas de validacion centralizadas |
| Pull request | Revision de cambios en autenticacion y autorizacion |
| CI | Tests de tokens manipulados |
| CD | Secretos inyectados por entorno |
| Operacion | Logs y alertas de validacion JWT |
| Mejora continua | Revision de incidentes y amenazas |

## Referencias de apoyo

- RFC 8725: JSON Web Token Best Current Practices: https://www.rfc-editor.org/rfc/rfc8725
- RFC 9700: Best Current Practice for OAuth 2.0 Security: https://www.rfc-editor.org/rfc/rfc9700.html
- Microsoft Learn - ASP.NET Core authentication: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/
