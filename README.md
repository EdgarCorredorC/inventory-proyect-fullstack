(ESP)

# Sistema de Gestión de Inventario (Fullstack)

Este proyecto es una solución para el control de inventarios. Está compuesto por un backend robusto en **.NET 9** (API REST) conectado a **PostgreSQL**, y un frontend dinámico desarrollado en **Angular**.

El sistema cuenta con autenticación segura mediante tokens JWT, manejo de CORS y un inicializador automatizado que estructura la base de datos localmente al arrancar.

---

## 📋 Requisitos Previos

Antes de comenzar, asegúrate de tener instalado lo siguiente en tu sistema:

*   [SDK de .NET 9.0](https://microsoft.com) o superior.
*   [PostgreSQL](https://postgresql.org) instalado de forma local (Recomendado v14 o superior).
*   [Node.js](https://nodejs.org) (Versión LTS recomendada v20 o v22).
*   [Angular CLI](https://angular.io) instalado globalmente (`npm install -g @angular/cli`).

---

## 🛠️ Paso 1: Configuración de la Base de Datos (PostgreSQL)

El proyecto cuenta con un sistema que crea las tablas automáticamente, pero requiere que la base de datos exista físicamente en tu servidor local.

1. Abre tu herramienta de gestión de PostgreSQL (pgAdmin, DBeaver o la consola psql).
2. Crea una base de datos vacía llamada exactamente: **`InventoryDB`**.
3. Abre el archivo `appsettings.json` en la carpeta del backend y asegúrate de que las credenciales coincidan con tu instalación local:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=InventoryDB;Username=TU_USUARIO;Password=TU_CONTRASENA"
   }
   ```
   *Nota: El archivo viene configurado por defecto con el usuario `postgres` y la contraseña `1234`.*

---

## ⚡ Paso 2: Ejecución del Backend (.NET)

1. Abre una terminal en la carpeta raíz del proyecto de la API (donde se encuentra el archivo `Program.cs`).
2. Restaura los paquetes e inicia el servidor ejecutando:
   ```bash
   dotnet run
   ```
3. **¿Qué sucederá automáticamente?**
   * El sistema detectará la base de datos `InventoryDB`, creará todo el esquema de tablas si no existen y sembrará los productos piloto de prueba con soporte completo para tildes (UTF-8).
   * La API quedará escuchando de forma fija en los puertos: `https://localhost:7000` y `http://localhost:5072`.

---

## 🎨 Paso 3: Ejecución del Frontend (Angular)

1. Abre una terminal nueva en la carpeta raíz del proyecto de Angular (donde se encuentra el archivo `package.json`).
2. Instala todas las dependencias del proyecto ejecutando:
   ```bash
   npm install
   ```
3. Inicia el servidor de desarrollo local de Angular con el comando:
   ```bash
   ng serve
   ```
4. Abre tu navegador web e ingresa a: **`http://localhost:4200`**.

---

## 🔒 Datos de Acceso para Pruebas (Autenticación JWT)

La API protege los endpoints de inventario mediante tokens. Para ingresar al sistema desde la interfaz de Angular o realizar pruebas directas, utiliza las siguientes credenciales de prueba preconfiguradas:

*   **Usuario:** `Usuario`
*   **Contraseña:** `1234`

Al iniciar sesión, el backend generará un token JWT válido por 2 horas para autorizar las solicitudes de carga de inventario y registro de movimientos (`Entry` / `Exit`).
