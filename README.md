# CRUD con Login - .NET Core + React

## Descripción
Este proyecto es una aplicación web que implementa un sistema de autenticación (Login) y operaciones CRUD (Crear, Leer, Actualizar, Eliminar).

El sistema fue desarrollado separando el backend y frontend.

---

## Objetivo
Desarrollar una aplicación web que permita gestionar información mediante un CRUD protegido por autenticación, aplicando el patrón MVC.

---

## Arquitectura

El proyecto está dividido en dos partes:

- Backend (.NET Core): API REST que maneja la lógica, autenticación y datos
- Frontend (React): Interfaz de usuario que consume la API

---

## Funcionalidades

- Inicio de sesión (Login)
- Protección de rutas
- CRUD básico de productos
- Validación mediante token
- Acceso restringido sin autenticación

---

## Credenciales de acceso

Usuario:
admin

Contraseña:
1234

---

## Seguridad

- No es posible acceder al CRUD sin iniciar sesión
- Las rutas protegidas requieren autenticación
- Si no existe token, el acceso es denegado

---

## Tecnologías utilizadas

- .NET Core
- React
- JavaScript
- HTML
- CSS

---

## Ejecución del proyecto

Backend (.NET):

cd ApiCrud
dotnet run

Frontend (React):

cd frontend
npm start

---

## Acceso

http://localhost:3000

---

## Video demostración

https://youtu.be/PCtBztbpahw

---

## Estructura del proyecto

CrudLogin/
│
├── ApiCrud/        Backend .NET Core
├── frontend/       Frontend React
└── README.md

---

## Autor

Proyecto realizado por: Thais Rojas
