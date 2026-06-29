# 07 - Conclusiones

El laboratorio confirma que un JWT con formato correcto no es necesariamente un token confiable. La codificacion Base64Url permite leer y modificar el payload, pero la seguridad depende de la firma y de la validacion contextual de los claims.

La API vulnerable ilustra un error comun: usar claims decodificados como si fueran datos verificados. Ese fallo permite una escalada de privilegios simulada al cambiar `role=user` por `role=admin`.

La API segura demuestra el comportamiento correcto: antes de autorizar, valida algoritmo, firma, issuer, audience y expiracion. Cuando el payload se modifica, la firma deja de coincidir y el token se rechaza.

Desde una perspectiva DevSecOps, la leccion principal es que la identidad debe tratarse como un control critico verificable. No basta con implementar autenticacion; es necesario probarla, monitorizarla y revisarla de forma continua.

Los tests automatizados incluidos convierten la vulnerabilidad en una evidencia reproducible. Esa evidencia puede integrarse en CI/CD para evitar regresiones en sistemas reales.

El proyecto debe mantenerse como material academico y local. El codigo vulnerable no debe reutilizarse en produccion.
