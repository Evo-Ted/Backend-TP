# Copilot Instructions

## Directives de projet
- Dans ce projet .NET 10 / EF Core récent, la configuration des contraintes CHECK doit utiliser la syntaxe ToTable(table => table.HasCheckConstraint(...)) plutôt que entity.HasCheckConstraint(...), devenue obsolète.