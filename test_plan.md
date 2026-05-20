# Plan de Pruebas: Seguridad y Validación de Productos

Este documento detalla los casos de prueba implementados para asegurar la integridad del sistema de Booking de Vuelos.

## 1. Módulo de Seguridad (Autenticación)

| Caso de Prueba | Entrada | Resultado Esperado | Estado |
| :--- | :--- | :--- | :--- |
| **CP-01**: Contraseña Corta | `123` | Bloqueado (Mínimo 8 caracteres) | ✅ |
| **CP-02**: Sin Mayúsculas | `password@123` | Bloqueado (Falta Mayúscula) | ✅ |
| **CP-03**: Sin Símbolos | `Password123` | Bloqueado (Falta Carácter Especial) | ✅ |
| **CP-04**: Registro Válido | `Admin@2024` | Registro Exitoso | ✅ |

## 2. Módulo de Productos (Vuelos)

| Caso de Prueba | Entrada | Resultado Esperado | Estado |
| :--- | :--- | :--- | :--- |
| **CP-05**: Fecha Inválida | Llegada < Salida | Error: "Fecha de llegada debe ser posterior" | ✅ |
| **CP-06**: Formato Número | `Vuelo123` | Error: "Formato debe ser SKW-100" | ✅ |
| **CP-07**: Duplicados | Nº Vuelo repetido | Error: "Ya existe un vuelo con ese número" | ✅ |
| **CP-08**: Campos Nulos | Falta Aerolínea | Error: "Aerolínea es obligatoria" | ✅ |

---
*Nota: Todas estas validaciones se ejecutan tanto en el DTO (DataAnnotations) como en la Capa de Negocio (Service).*
