# Guía de Testing de Seguridad - AP01 Repuestos Automotrices

## Pruebas de Seguridad Manual

### Test 1: SQL Injection en Búsqueda

#### Propósito
Verificar que el campo de búsqueda está protegido contra inyección SQL.

#### Pasos
1. Acceder a la página de Repuestos
2. En el campo de búsqueda, ingresar: `'; DROP TABLE Repuestos; --`
3. Presionar "Buscar"

#### Resultado Esperado
✅ **DEBE FALLAR LA INYECCIÓN**: El sistema debe devolver una búsqueda normal sin ejecutar comandos SQL maliciosos. Los datos permanecen intactos.

#### Razón Técnica
El parámetro SQL ahora usa tipo explícito `SqlDbType.NVarChar, 100`, lo que previene que el texto sea interpretado como código SQL.

---

### Test 2: XSS en Creación de Repuesto

#### Propósito
Verificar que los campos de entrada están protegidos contra inyección XSS.

#### Pasos
1. Acceder a "Crear Repuesto"
2. En el campo "Nombre", ingresar: `<script>alert('XSS')</script>`
3. Completar otros campos (Código, Marca, Precio, Stock, Categoría)
4. Presionar "Crear"

#### Resultado Esperado
✅ **DEBE SANITIZARSE**: 
- El campo de nombre debe almacenar: `script alert XSS script`
- No debe haber ejecución de JavaScript
- No debe mostrar popup de alert

#### Razón Técnica
La función `SanitizeInput()` remueve caracteres peligrosos: `<>\"'`

---

### Test 3: XSS en Búsqueda

#### Propósito
Verificar que el campo de búsqueda está protegido contra XSS.

#### Pasos
1. Acceder a la página de Repuestos
2. En el campo de búsqueda, ingresar: `<img src=x onerror="alert('XSS')">`
3. Presionar "Buscar"

#### Resultado Esperado
✅ **DEBE SANITIZARSE**: 
- El texto debe tratarse como búsqueda literal
- No debe ejecutarse JavaScript
- No debe mostrar popup de alert

#### Razón Técnica
La búsqueda pasa por `SanitizeInput()` que remueve caracteres HTML peligrosos.

---

### Test 4: Fuerza Bruta en Búsqueda

#### Propósito
Verificar que hay límite de tamaño en parámetros de búsqueda.

#### Pasos
1. Acceder a la página de Repuestos
2. Generar un string de 1000+ caracteres
3. Enviar como parámetro de búsqueda

#### Resultado Esperado
✅ **DEBE LIMITARSE**:
- Máximo 100 caracteres aceptados en búsqueda
- El parámetro SQL limita a 100: `SqlDbType.NVarChar, 100`

---

### Test 5: Validación de Campos en Creación

#### Propósito
Verificar validaciones en múltiples capas.

#### Pasos
1. Intentar crear repuesto con:
   - Código vacío
   - Código > 20 caracteres
   - Nombre > 100 caracteres
   - Precio negativo o cero
   - Stock negativo

#### Resultado Esperado
✅ **DEBE RECHAZAR ENTRADA INVÁLIDA**:
- Mostrar mensaje de error específico
- No permitir guardar datos inválidos
- Mantener datos de formulario para corrección

#### Validaciones Aplicadas
- Modelo: Data Annotations (Required, StringLength, Range)
- Negocio: Validaciones de reglas de negocio
- Datos: Parámetros SQL con tipo explícito

---

### Test 6: Headers de Seguridad

#### Propósito
Verificar que se envían headers de seguridad HTTP.

#### Herramientas
- Usar navegador (F12 > Network)
- O comando: `curl -v http://localhost:5000/`

#### Resultado Esperado
✅ **DEBE VER HEADERS**:
```
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
X-XSS-Protection: 1; mode=block
Referrer-Policy: strict-origin-when-cross-origin
Permissions-Policy: geolocation=(), microphone=(), camera=()
```

---

### Test 7: CSRF Protection

#### Propósito
Verificar que POST/PUT/DELETE requieren token CSRF.

#### Pasos
1. Capturar formulario de creación
2. Intentar POST sin el token `__RequestVerificationToken`
3. Observar respuesta

#### Resultado Esperado
✅ **DEBE RECHAZAR**:
- Error 400 (Bad Request) o 403 (Forbidden)
- Mensaje "El token de verificación de solicitud no es válido."

---

### Test 8: Restricción de Host Header

#### Propósito
Verificar que solo hosts autorizados son aceptados.

#### Pasos
1. Usar curl con header Host diferente:
```bash
curl -H "Host: attacker.com" http://localhost:5000/
```

#### Resultado Esperado
✅ **PUEDE DEPENDER DE CONFIGURACIÓN**:
- En desarrollo: puede funcionar (AllowedHosts: localhost,127.0.0.1)
- En producción: debe rechazar hosts no autorizados

---

## Pruebas Automatizadas Recomendadas

### Usando Playwright/Selenium

```csharp
[TestClass]
public class SecurityTests
{
	[TestMethod]
	public void SearchField_ShouldNotAllowSQLInjection()
	{
		// Arrange
		string maliciousInput = "'; DROP TABLE Repuestos; --";

		// Act
		var results = service.Listar(maliciousInput);

		// Assert
		Assert.IsNotNull(results);
		Assert.IsFalse(results.Any());
	}

	[TestMethod]
	public void CreateRepuesto_ShouldSanitizeXSSAttempt()
	{
		// Arrange
		var repuesto = new Repuesto
		{
			Codigo = "R001",
			Nombre = "<script>alert('XSS')</script>",
			Marca = "Test",
			Precio = 100,
			Stock = 10,
			IdCategoria = 1
		};

		// Act
		service.Crear(repuesto, out var mensaje);

		// Assert
		Assert.AreEqual("Repuesto registrado correctamente.", mensaje);
		Assert.AreNotEqual("<script>alert('XSS')</script>", repuesto.Nombre);
	}
}
```

---

## Herramientas de Testing de Seguridad

### Escaneo de Vulnerabilidades Estáticas

```bash
# OWASP ZAP (gratuito)
# https://www.zaproxy.org/

# Burp Suite Community
# https://portswigger.net/burp/communitydownload

# Acunetix (comercial)
# https://www.acunetix.com/
```

### Auditoría de Dependencias

```bash
# NuGet Audit
dotnet package-info --dry-run --audit

# Snyk (integración con GitHub)
# https://snyk.io/

# GitHub Security Advisories
# https://docs.github.com/en/code-security/security-advisories
```

---

## Checklist de Testing

- [ ] SQL Injection en búsqueda: Parámetro > 100 caracteres rechazado
- [ ] XSS en nombre de repuesto: `<script>` removido
- [ ] XSS en búsqueda: Tags HTML sanitizados
- [ ] Validación de campos vacíos: Rechazados
- [ ] Validación de rangos: Precios/Stock negativos rechazados
- [ ] Headers CSRF: Token requerido en POST
- [ ] Headers HTTP Security: Presentes en respuestas
- [ ] Hosts autorizados: Solo localhost aceptado (desarrollo)
- [ ] Conexión a BD: Con encriptación habilitada
- [ ] Límite de solicitud: Max 100MB por solicitud

---

## Logs de Auditoría (Cuando esté implementado)

```log
[2024-01-15 10:30:45] INFO: Repuesto creado - ID: 1, Código: R001, Usuario: admin
[2024-01-15 10:31:20] INFO: Repuesto actualizado - ID: 1, Cambios: Precio, Stock
[2024-01-15 10:32:00] WARNING: Búsqueda sospechosa - Parámetro: '; DROP TABLE
[2024-01-15 10:33:15] ERROR: Acceso denegado - Usuario no autenticado
```

---

## Resultados Esperados Después de Correcciones

| Vulnerabilidad | Antes | Después |
|---|---|---|
| SQL Injection | ❌ Vulnerable | ✅ Seguro |
| XSS | ❌ Vulnerable | ✅ Seguro |
| CSRF | ⚠️ Parcial | ✅ Completo |
| Headers Security | ❌ Ausentes | ✅ Presentes |
| Input Validation | ⚠️ Básica | ✅ Multicapa |

---

**Última actualización**: 2024
**Responsable**: Equipo de Seguridad
**Estado**: Pronto para pruebas de penetración
