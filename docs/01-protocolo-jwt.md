# 01 - Protocolo JWT

## Definicion

JSON Web Token (JWT) es un formato compacto para representar claims entre dos partes. Se usa habitualmente en APIs HTTP para transportar informacion de identidad y autorizacion, aunque el estandar no obliga a que se use exclusivamente para autenticacion.

Un JWT firmado se denomina JWS. Su estructura habitual es:

```text
base64url(header).base64url(payload).base64url(signature)
```

## Header

El header describe metadatos del token. En este laboratorio se usa:

```json
{
  "alg": "HS256",
  "typ": "JWT"
}
```

El campo `alg` es critico. Una implementacion segura no debe aceptar cualquier algoritmo indicado por el cliente. Debe comparar contra una lista cerrada de algoritmos permitidos.

## Payload

El payload contiene claims. Estos claims no estan cifrados: estan codificados con Base64Url y pueden leerse sin clave.

Claims usados en el laboratorio:

| Claim | Significado | Validacion esperada |
| --- | --- | --- |
| `sub` | Sujeto o usuario | Debe existir |
| `name` | Nombre mostrado | Informativo |
| `role` | Rol de autorizacion | Solo confiable tras validar firma |
| `iss` | Emisor | Debe coincidir con el emisor esperado |
| `aud` | Audiencia | Debe coincidir con la API destino |
| `iat` | Fecha de emision | Debe ser razonable |
| `nbf` | No valido antes de | No debe estar en el futuro |
| `exp` | Expiracion | Debe existir y estar en el futuro |
| `jti` | Identificador de token | Util para auditoria y revocacion |

## Signature

La firma protege la integridad del header y del payload. En `HS256`, la firma se calcula con HMAC-SHA256:

```text
HMACSHA256(base64url(header) + "." + base64url(payload), secret)
```

Si alguien modifica el payload, la firma deja de coincidir. Una API segura debe recalcular la firma y rechazar el token si no coincide.

## Expiracion

El claim `exp` reduce la ventana de uso de un token. Un token sin expiracion o con expiracion excesiva aumenta el impacto si se filtra o reutiliza. En este laboratorio se usa una expiracion de 60 minutos.

## Issuer y audience

`iss` identifica quien emitio el token. `aud` identifica para quien fue emitido. Validar ambos evita aceptar tokens creados para otro sistema o emitidos por una fuente no confiable.

## Algoritmos

Buenas practicas:

- Rechazar `none`.
- No elegir el algoritmo en base a confianza ciega en el header.
- Usar una lista cerrada de algoritmos permitidos.
- Separar claves simetricas y asimetricas.
- Evitar confusion de algoritmos entre HMAC y RSA/ECDSA.

## Riesgo principal

El error estudiado aparece cuando la aplicacion decodifica el payload y usa claims como `role` sin validar la firma. En ese caso, el token funciona como una entrada de usuario no confiable.

## Referencias de apoyo

- RFC 7519: JSON Web Token (JWT): https://www.rfc-editor.org/rfc/rfc7519
- RFC 8725: JSON Web Token Best Current Practices: https://www.rfc-editor.org/rfc/rfc8725
- OpenID Connect Core 1.0: https://openid.net/specs/openid-connect-core-1_0.html
- OWASP JSON Web Token Cheat Sheet: https://cheatsheetseries.owasp.org/cheatsheets/JSON_Web_Token_for_Java_Cheat_Sheet.html
