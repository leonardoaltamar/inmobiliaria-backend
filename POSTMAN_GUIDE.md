# 📋 Guía Completa de Postman - API Inmobiliaria

## 🚀 Configuración Inicial

### 1. **Variables de Entorno en Postman**
Crea un Environment en Postman con estas variables:
- **Variable:** `base_url`
- **Value:** `http://localhost:5249`

---

## 🏗️ **Secuencia de Pruebas Completa**

### **PASO 1: Verificar que la API está funcionando**

**GET** - Obtener todos los propietarios
```
{{base_url}}/api/owners
```
- **Headers:** `Content-Type: application/json`
- **Resultado esperado:** Array vacío `[]` (primera vez)

---

## 👤 **OWNERS (Propietarios)**

### **PASO 2: Crear primer propietario**

**POST** - Crear propietario
```
{{base_url}}/api/owners
```

**Headers:**
```
Content-Type: application/json
```

**Body (JSON):**
```json
{
  "name": "Roberto Silva Medina",
  "address": "Carrera 11 #85-32, Chapinero Norte, Bogotá",
  "photo": "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=150",
  "birthday": "1978-08-15T00:00:00"
}
```

**✅ Resultado esperado:** Status 201, objeto con `idOwner: 1`

### **PASO 3: Crear segundo propietario**

**POST** - Crear propietario
```
{{base_url}}/api/owners
```

**Body (JSON):**
```json
{
  "name": "María Elena García",
  "address": "Avenida 19 #120-30, Usaquén, Bogotá",
  "photo": "https://images.unsplash.com/photo-1494790108755-2616b612b786?w=150",
  "birthday": "1985-03-20T00:00:00"
}
```

**✅ Resultado esperado:** Status 201, objeto con `idOwner: 2`

### **PASO 4: Verificar propietarios creados**

**GET** - Obtener todos los propietarios
```
{{base_url}}/api/owners
```

**✅ Resultado esperado:** Array con 2 propietarios

---

## 🏠 **PROPERTIES (Propiedades)**

### **PASO 5: Crear primera propiedad**

**POST** - Crear propiedad
```
{{base_url}}/api/properties
```

**Headers:**
```
Content-Type: application/json
```

**Body (JSON):**
```json
{
  "name": "Apartamento Moderno Zona Rosa",
  "address": "Carrera 13 #93-15, Zona Rosa, Bogotá",
  "price": 450000000,
  "codeInternal": "ZR-APT-001",
  "year": 2022,
  "idOwner": 1
}
```

**✅ Resultado esperado:** Status 201, objeto con `idProperty: 1`

### **PASO 6: Crear segunda propiedad**

**POST** - Crear propiedad
```
{{base_url}}/api/properties
```

**Body (JSON):**
```json
{
  "name": "Casa Familiar Chapinero",
  "address": "Calle 72 #11-45, Chapinero, Bogotá",
  "price": 650000000,
  "codeInternal": "CH-CASA-002",
  "year": 2020,
  "idOwner": 2
}
```

**✅ Resultado esperado:** Status 201, objeto con `idProperty: 2`

### **PASO 7: Crear tercera propiedad**

**POST** - Crear propiedad
```
{{base_url}}/api/properties
```

**Body (JSON):**
```json
{
  "name": "Oficina Empresarial Centro",
  "address": "Carrera 7 #32-16, Centro, Bogotá",
  "price": 280000000,
  "codeInternal": "CT-OFC-003",
  "year": 2021,
  "idOwner": 1
}
```

**✅ Resultado esperado:** Status 201, objeto con `idProperty: 3`

---

## 🖼️ **PROPERTY IMAGES (Imágenes)**

### **PASO 8: Agregar imágenes a la primera propiedad**

**POST** - Crear imagen con URL
```
{{base_url}}/api/propertyimages
```

**Headers:**
```
Content-Type: application/json
```

**Body (JSON):**
```json
{
  "file": "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800",
  "enabled": true,
  "idProperty": 1
}
```

**✅ Resultado esperado:** Status 201, imagen creada

### **PASO 9: Agregar segunda imagen**

**POST** - Crear imagen
```
{{base_url}}/api/propertyimages
```

**Body (JSON):**
```json
{
  "file": "https://images.unsplash.com/photo-1484154218962-a197022b5858?w=800",
  "enabled": true,
  "idProperty": 1
}
```

### **PASO 10: Agregar imagen a segunda propiedad**

**POST** - Crear imagen
```
{{base_url}}/api/propertyimages
```

**Body (JSON):**
```json
{
  "file": "https://images.unsplash.com/photo-1570129477492-45c003edd2be?w=800",
  "enabled": true,
  "idProperty": 2
}
```

---

## 📊 **PROPERTY TRACES (Historial)**

### **PASO 11: Agregar trace a primera propiedad**

**POST** - Crear trace
```
{{base_url}}/api/propertytraces
```

**Headers:**
```
Content-Type: application/json
```

**Body (JSON):**
```json
{
  "dateSale": "2024-11-03T14:30:00",
  "name": "Venta Inicial",
  "value": 450000000,
  "tax": 22500000,
  "idProperty": 1
}
```

### **PASO 12: Agregar segundo trace**

**POST** - Crear trace
```
{{base_url}}/api/propertytraces
```

**Body (JSON):**
```json
{
  "dateSale": "2024-10-15T09:00:00",
  "name": "Remodelación Baños",
  "value": 15000000,
  "tax": 750000,
  "idProperty": 1
}
```

### **PASO 13: Agregar trace a segunda propiedad**

**POST** - Crear trace
```
{{base_url}}/api/propertytraces
```

**Body (JSON):**
```json
{
  "dateSale": "2024-09-20T16:00:00",
  "name": "Compra Original",
  "value": 650000000,
  "tax": 32500000,
  "idProperty": 2
}
```

---

## 🔍 **CONSULTAS Y VERIFICACIONES**

### **PASO 14: Obtener todas las propiedades (con imágenes y traces)**

**GET** - Obtener propiedades completas
```
{{base_url}}/api/properties
```

**✅ Resultado esperado:** Array con 3 propiedades, cada una con `mainImage`, `propertyImages[]` y `propertyTraces[]`

### **PASO 15: Obtener propiedad específica**

**GET** - Obtener propiedad por ID
```
{{base_url}}/api/properties/1
```

**✅ Resultado esperado:** Propiedad completa con todas sus relaciones

### **PASO 16: Filtrar propiedades por precio**

**GET** - Filtrar por precio mínimo y máximo
```
{{base_url}}/api/properties?minPrice=400000000&maxPrice=500000000
```

**✅ Resultado esperado:** Solo la propiedad de 450M (Apartamento Zona Rosa)

### **PASO 17: Filtrar propiedades por propietario**

**GET** - Filtrar por propietario
```
{{base_url}}/api/properties?idOwner=1
```

**✅ Resultado esperado:** 2 propiedades (Apartamento Zona Rosa + Oficina Centro)

### **PASO 18: Buscar propiedades por nombre**

**GET** - Búsqueda por texto
```
{{base_url}}/api/properties/search?query=casa
```

**✅ Resultado esperado:** "Casa Familiar Chapinero"

### **PASO 19: Buscar por dirección**

**GET** - Búsqueda por dirección
```
{{base_url}}/api/properties/search?query=centro
```

**✅ Resultado esperado:** "Oficina Empresarial Centro"

### **PASO 20: Obtener imágenes de una propiedad**

**GET** - Imágenes por propiedad
```
{{base_url}}/api/propertyimages/property/1
```

**✅ Resultado esperado:** Array con 2 imágenes

### **PASO 21: Obtener traces de una propiedad**

**GET** - Traces por propiedad
```
{{base_url}}/api/propertytraces/property/1
```

**✅ Resultado esperado:** Array con 2 traces (Venta + Remodelación)

---

## ✅ **VERIFICACIÓN FINAL**

### **PASO 22: Verificar datos completos**

**GET** - Verificar estructura completa
```
{{base_url}}/api/properties
```

**Verificar que cada propiedad tenga:**
- ✅ `mainImage` (primera imagen)
- ✅ `propertyImages[]` (todas las imágenes)
- ✅ `propertyTraces[]` (todo el historial)
- ✅ Datos básicos (name, address, price, etc.)

---

## 🛠️ **PRUEBAS DE ACTUALIZACIÓN**

### **PASO 23: Actualizar propietario**

**PUT** - Actualizar propietario
```
{{base_url}}/api/owners/1
```

**Body (JSON):**
```json
{
  "idOwner": 1,
  "name": "Roberto Silva Medina (Actualizado)",
  "address": "Carrera 11 #85-32, Chapinero Norte, Bogotá",
  "photo": "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=150",
  "birthday": "1978-08-15T00:00:00"
}
```

### **PASO 24: Actualizar propiedad**

**PUT** - Actualizar propiedad
```
{{base_url}}/api/properties/1
```

**Body (JSON):**
```json
{
  "idProperty": 1,
  "name": "Apartamento Moderno Zona Rosa (Renovado)",
  "address": "Carrera 13 #93-15, Zona Rosa, Bogotá",
  "price": 480000000,
  "codeInternal": "ZR-APT-001",
  "year": 2022,
  "idOwner": 1
}
```

---

## 🚨 **PRUEBAS DE ERRORES**

### **PASO 25: Probar errores comunes**

**POST** - Crear propiedad con propietario inexistente
```
{{base_url}}/api/properties
```

**Body (JSON):**
```json
{
  "name": "Propiedad Errónea",
  "address": "Dirección de prueba",
  "price": 100000000,
  "codeInternal": "ERROR-001",
  "year": 2023,
  "idOwner": 999
}
```

**✅ Resultado esperado:** Status 400 o 500 con mensaje de error

### **PASO 26: Buscar propiedad inexistente**

**GET** - Buscar ID inexistente
```
{{base_url}}/api/properties/999
```

**✅ Resultado esperado:** Status 404 con mensaje "Property not found"

---

## 📝 **NOTAS IMPORTANTES**

### **Tips para Postman:**
1. **Guarda la colección** con todos estos requests
2. **Usa Variables** para `{{base_url}}` 
3. **Ordena los requests** en carpetas (Owners, Properties, etc.)
4. **Copia los IDs** de las respuestas para usar en requests posteriores
5. **Verifica Status Codes** en cada request

### **Estados de la API:**
- **200 OK** - Consulta exitosa
- **201 Created** - Recurso creado
- **400 Bad Request** - Datos inválidos
- **404 Not Found** - Recurso no encontrado
- **500 Internal Server Error** - Error del servidor

### **Orden recomendado:**
1. Crear Owners primero
2. Crear Properties (con idOwner válido)
3. Agregar Images y Traces
4. Hacer consultas y búsquedas
5. Probar actualizaciones
6. Verificar errores

¡Con esta guía tienes una API completamente funcional y probada! 🎉