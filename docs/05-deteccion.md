# 05 - Deteccion

## Objetivo de deteccion

La deteccion busca identificar intentos de uso de JWT invalidos, manipulados o incoherentes con la actividad esperada del usuario.

## Eventos relevantes

Una API segura deberia registrar:

- Fallos de validacion de firma.
- Algoritmos no permitidos.
- Tokens expirados.
- Issuer o audience no esperados.
- Accesos denegados por rol insuficiente.
- Uso repetido de tokens invalidos desde la misma IP.
- Cambios anormales de rol para el mismo `sub`.

## Indicadores tecnicos

| Indicador | Interpretacion |
| --- | --- |
| Firma invalida | Posible manipulacion de header o payload |
| `alg=none` | Intento de degradar validacion |
| `aud` no esperado | Token emitido para otro servicio |
| `iss` desconocido | Emisor no confiable |
| `exp` ausente | Token no conforme a politica |
| Mismo `jti` con payload distinto | Posible token alterado |
| Muchos `401` seguidos | Prueba automatizada o abuso |

## Logs recomendados

Campos utiles:

- Timestamp UTC.
- Endpoint solicitado.
- Resultado HTTP.
- Motivo de rechazo.
- `sub`, si el token se pudo leer sin confiar en el.
- `jti`, si existe.
- IP origen.
- User-Agent.
- Correlation ID.

No se deben registrar tokens completos ni secretos. Si se necesita correlacion, puede registrarse un hash del token o del `jti`.

## Deteccion en SIEM

Ejemplos de reglas:

| Regla | Condicion | Severidad |
| --- | --- | --- |
| JWT firma invalida repetida | Mas de 5 eventos en 10 minutos por IP | Media |
| Intento administrativo con token invalido | `endpoint=/admin` y motivo `firma invalida` | Alta |
| Rol anomalo | Usuario historicamente no admin reclama `role=admin` | Alta |
| Issuer inesperado | `iss` distinto al configurado | Alta |

## Respuesta

Ante evidencia de manipulacion:

1. Preservar logs.
2. Identificar tokens, usuarios e IPs afectados.
3. Revocar sesiones o claves si procede.
4. Rotar secretos si hay sospecha de exposicion.
5. Revisar reglas de autorizacion.
6. Incorporar tests de regresion.
