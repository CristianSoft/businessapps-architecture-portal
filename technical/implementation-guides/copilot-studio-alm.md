# Guide · Copilot Studio ALM

**Outcome:** Copilot Studio agents developed in DEV, stored in Git and deployed to TEST and PROD by pipelines, with evaluation gates.

## 1. Flow

```mermaid
%%{init: {'theme':'base','themeVariables':{'fontFamily':'Segoe UI, Inter, sans-serif','primaryColor':'#ffffff','primaryTextColor':'#1b2240','primaryBorderColor':'#1b2240','lineColor':'#5b5bd6','secondaryColor':'#eef0fb','tertiaryColor':'#f6f7fb'}}}%%
flowchart LR
    classDef accent fill:#eef0fb,stroke:#5b5bd6,stroke-width:1.5px,color:#1b2240
    A["Build agent in DEV<br/>(inside solution)"] --> B["Export + unpack<br/>to Git"]
    B --> C["PR review<br/>(instructions, topics,<br/>tool descriptions)"]
    C --> D["Build managed<br/>+ solution checker"]
    D --> E["Deploy TEST<br/>+ settings file"]
    E --> F["Run evaluation<br/>test set"]:::accent
    F -->|pass| G["Approve → PROD"]
    F -->|fail| A
    G --> H["Publish agent<br/>+ smoke test"]
```

## 2. Prepare the agent for ALM

1. **Create the agent inside a solution** (not the default solution). Use the organisation's publisher.
2. Replace hard-coded values with **environment variables**: API base URLs, SharePoint site URLs, feature flags.
3. Use **connection references** for every connector, flow and tool.
4. Put the **agent flows** used by the agent in the same solution (or a lower-layer solution).
5. Keep the **knowledge sources** that are environment-specific (for example SharePoint sites) parameterised.

## 3. Source control layout

```text
solutions/
  ctso_ServiceAgents/
    src/                      # pac solution unpack output
      bots/ctso_customeragent/
        bot.xml
        configuration.json
      botcomponents/          # topics, knowledge, tools as YAML/XML
      environmentvariabledefinitions/
      Workflows/              # agent flows
    deploymentSettings/
      test.json
      prod.json
tests/
  agents/customeragent.testset.csv
```

## 4. Deployment settings file

```json
{
  "EnvironmentVariables": [
    { "SchemaName": "ctso_OrdersApiBaseUrl", "Value": "https://api-test.contoso.com/orders" },
    { "SchemaName": "ctso_KnowledgeSiteUrl", "Value": "https://contoso.sharepoint.com/sites/support-test" }
  ],
  "ConnectionReferences": [
    {
      "LogicalName": "ctso_sharedorders_connref",
      "ConnectionId": "00000000000000000000000000000000",
      "ConnectorId": "/providers/Microsoft.PowerApps/apis/shared_ctso-5forders"
    }
  ]
}
```

Generate a template from a solution file with `pac solution create-settings --solution-zip ./out/ctso_ServiceAgents.zip --settings-file ./deploymentSettings/test.json`.

## 5. Pipeline steps

See the full workflow in [code/alm/github-actions/deploy-solution.yml](../../code/alm/github-actions/deploy-solution.yml). The core commands:

```bash
pac solution export --name ctso_ServiceAgents --path ./out/ctso_ServiceAgents.zip --managed false
pac solution unpack --zipfile ./out/ctso_ServiceAgents.zip --folder ./solutions/ctso_ServiceAgents/src --allowDelete
pac solution pack   --zipfile ./out/ctso_ServiceAgents_managed.zip --folder ./solutions/ctso_ServiceAgents/src --packagetype Managed
pac solution import --path ./out/ctso_ServiceAgents_managed.zip --settings-file ./deploymentSettings/test.json --activate-plugins --publish-changes
```

## 6. Evaluation gate

1. Maintain a **test set** in source control (utterance, expected outcome, expected tool, category).
2. After import into TEST, run the evaluation (Copilot Studio agent evaluation, or a script that calls the agent through the Direct Line / Copilot Studio client and scores the responses).
3. Fail the pipeline if the pass rate drops below the threshold (for example 90 % overall, 100 % for safety cases).

## 7. Post-deployment

- **Publish** the agent in the target environment (required for changes to reach channels).
- Verify **authentication settings** and **channels**, which may need configuration per environment.
- Check that analytics are flowing to Application Insights.

## Common pitfalls

| Pitfall | Fix |
|---|---|
| Agent built outside a solution | Add it to a solution before the first export |
| Connection not shared with the deployment identity | Share the connection or use a service account owner |
| Topics refer to a hard-coded URL | Move the URL to an environment variable |
| Changes not visible after import | Publish the agent |
| Unmanaged edits in TEST | Lock down maker permissions in TEST and PROD |

*Engineer Verduga*
