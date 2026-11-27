# Dataverse Plug-in: Discount Limit

Implements [ADR-004](../../../technical/adr/adr-004-server-side-business-logic.md): the maximum discount on an opportunity line is enforced **server-side**, so the rule holds for every channel, Copilot Studio agents included.

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
sequenceDiagram
    participant C as Caller (app · API · flow · agent)
    participant D as Dataverse pipeline
    participant P as DiscountLimitPlugin (PreOperation)
    C->>D: Update opportunityproduct (manualdiscountamount)
    D->>P: Execute (Target + PreImage)
    P->>P: discount % vs. role-based limit
    alt within limit
        P-->>D: continue
        D-->>C: 204 OK
    else exceeds limit
        P-->>D: InvalidPluginExecutionException
        D-->>C: 400 "Discount exceeds your approval limit…"
    end
```

## Build and register

```bash
sn -k Contoso.Sales.Plugins.snk           # one-time strong-name key (do not commit it to public repos)
dotnet build -c Release
pac plugin push --pluginFile bin/Release/net462/Contoso.Sales.Plugins.dll   # update an existing registration
```

Register the step with the Plug-in Registration Tool, using the settings in the header comment of `DiscountLimitPlugin.cs`.

## Why PreOperation?

- It runs **inside the database transaction**, so throwing an exception rolls back the save.
- It runs **after** pre-validation security checks, so the caller is already authorised to update the row.
- Modifying `Target` here would also be persisted without an extra update call. This plug-in only validates.

*Engineer Verduga*
