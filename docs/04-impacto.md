# 04 - Impacto

## Impacto tecnico

Una validacion debil de JWT rompe la frontera entre autenticacion y autorizacion. Si la API acepta claims manipulados, cualquier decision basada en esos claims queda comprometida.

Impactos tecnicos posibles:

- Acceso a endpoints administrativos.
- Modificacion o eliminacion de recursos protegidos.
- Lectura de datos de otros usuarios.
- Suplantacion de roles funcionales.
- Bypass de controles de autorizacion.
- Dificultad para atribuir acciones a una identidad real.

## Impacto de negocio

| Area | Consecuencia |
| --- | --- |
| Confidencialidad | Exposicion de informacion sensible |
| Integridad | Cambios no autorizados en datos o configuracion |
| Disponibilidad | Acciones administrativas abusivas podrian degradar el servicio |
| Cumplimiento | Riesgo en auditorias, privacidad y controles regulatorios |
| Reputacion | Perdida de confianza en la plataforma |
| Operacion | Investigacion forense y respuesta a incidente mas costosas |

## Severidad

La severidad depende del alcance de los permisos ligados al claim manipulado. Si `role=admin` habilita operaciones criticas, el riesgo puede considerarse alto o critico.

Factores que incrementan el riesgo:

- Tokens con larga duracion.
- Ausencia de validacion de firma.
- Falta de logs de autorizacion.
- Roles con demasiados permisos.
- Uso de la misma clave en varios entornos.
- Ausencia de pruebas automatizadas de seguridad.

## Alcance academico

En este proyecto el impacto se limita a una API local de laboratorio. No se usan datos reales, servicios externos ni credenciales productivas.
