# Original mobile UI → MVC page mapping

| Original Expo screen / route | MVC page | Access |
|---|---|---|
| `(auth)/login` | `Account/Login` | Anonymous |
| `(auth)/signup` | `Account/Register` | Anonymous |
| `(admin)/index` | `Dashboard/Index` (admin presentation) | Admin |
| `(admin)/history` | `Records/Index` + `Records/Export` | Admin |
| `(admin)/projects` | `Projects/Index` + `Equipment/Models` | Admin |
| `(admin)/profile` | `Profile/Index` | Admin |
| `(admin)/attention` | `Attention/Index` | Admin |
| `(admin)/team` / `app/team` | `Team/Index` + `Team/Create` + `Team/Edit` | Admin |
| `company-settings` | `Company/Settings` | Admin |
| `(tech)/index` | `Dashboard/Index` (technician presentation) | Technician |
| `(tech)/records` | `Records/Index` | Technician |
| `(tech)/attention` | `Attention/Index` (read-only) | Technician |
| `(tech)/profile` | `Profile/Index` | Technician |
| `service/new` | `Service/Create` | Technician |
| `install-unit` | `Equipment/Install` | Technician |
| `unit/[id]` | `Units/Details` | Signed-in users in the same company |

The responsive CSS uses the supplied theme colors, card spacing, pills, rounded controls, and logo mark. On small screens the web navigation collapses to a compact bottom navigation bar, preserving the original app's mobile-first navigation feel.


## Admin CRUD additions

The existing navy/teal visual system is preserved. Admin management rows now include Edit, Deactivate/Reactivate, and Delete permanently actions for technicians, AC models, and projects. Edit operations use the same narrow white form-card styling as the existing create pages. Destructive actions use browser confirmation prompts and AJAX POST requests with antiforgery protection. Project/AC model confirmations explicitly warn that related equipment and service history will be deleted as well.
