# AI Guide: GreenCycle

## Contents

- [Two kinds of AI](#two-kinds-of-ai)
- [Part 1: Trained models](#part-1-trained-models)
- [Part 2: LLM calls](#part-2-llm-calls)
- [Part 3: AI-native UX](#part-3-ai-native-ux)
- [Part 4: AI as a developer tool](#part-4-ai-as-a-developer-tool)

---

## Two kinds of AI

| | Trained models | LLM calls |
|---|---|---|
| Use it for | Labels and numbers: categories, volumes, odd weighings | Words: item lists, recycling help |
| Where it runs | Inside the API, from model files you train | A language model behind `IChatClient` |
| Cost per call | Zero | Zero with Ollama. A small fee with a hosted provider. |
| Rule | Models and the database decide numbers | The LLM only writes words from the input you give it |

- Your pod must explain why each feature uses its approach.

---

## Part 1: Trained models

### Data

- `tools/GreenCycle.DataGen` creates 2 years of pickups across 5 zones.
- Households recycle every 2 to 6 weeks.
- Volumes rise for festival clean-ups and fall in the monsoon.
- A file of about 600 item names carries category labels.
- The generator plants fakes in about 1% of weighings. A truth file marks them.
- Your pod must explain these rules in Q&A.

### Model A: Item name to category

| Item | Choice |
|---|---|
| Input | Item name as typed, such as "old Nokia phone" |
| Label | Paper, plastic, metal, glass, e-waste, textile or other |
| Trainer | `FeaturizeText` and `SdcaMaximumEntropy` |
| Baseline | Keyword lookup |
| Metrics | Macro accuracy, recall per class, confusion matrix |
| Use | Suggests categories that the household confirms |

### Model B: Pickup volume forecast (SSA)

| Item | Choice |
|---|---|
| Series | Weekly kilograms per zone and category |
| Trainer | `ForecastBySsa` from Microsoft.ML.TimeSeries |
| Horizon | 8 weeks, with 90% bounds |
| Baseline | Same week last year |
| Metrics | MAE |
| Use | Recycler dashboard and collector planning |

### Model C: Suspicious weighing (anomaly detection)

| Item | Choice |
|---|---|
| Input | Each household's weighing history per category |
| Trainer | `DetectIidSpike` or `DetectSpikeBySsa` |
| Baseline | A 3-sigma rule |
| Metrics | Precision and recall on the planted fakes |
| Use | Flags for the collector and admin. The model blocks nothing. |

### Serving

```csharp
builder.Services.AddPredictionEnginePool<ModelInput, ModelOutput>()
    .FromFile(modelName: "category", filePath: "models/category.zip", watchForChanges: true);
```

- Put prediction endpoints under `/api/v1/predictions/`.
- Return the value, its range or confidence, `modelVersion` and `trainedOn`.
- Return 503 ProblemDetails when a model file is missing. The API must not crash.
- Log the model version and the latency. Never log personal data.

### Quality gate in CI

1. CI generates data with a fixed seed.
2. CI runs `ML.Trainer train-all`. The trainer writes `models/metrics.json`.
3. CI runs `ML.Trainer gate`.
4. The gate fails the build when a model misses its threshold or loses to its baseline.
5. The repository variable `ENABLE_MODEL_GATE=true` switches the job on.

### Responsible use

- The anomaly model only flags. A person decides.
- The household can see a flag's reason and challenge it.
- The ledger only grows. A correction is a new entry, so you can trace every point.
- Estimates are ranges. Credits always come from the scale reading and the published rate.
- Write `docs/model-card.md`. List the data, weak spots and retraining plan for each model.

---

## Part 2: LLM calls

### One interface, many providers

```csharp
var llm = builder.Configuration.GetSection("Llm");
builder.Services.AddChatClient(sp => llm["Provider"] switch
{
    "Ollama"      => new OllamaApiClient(new Uri(llm["Endpoint"]!), llm["Model"]), // OllamaSharp
    "AzureOpenAI" => /* Azure OpenAI client .AsIChatClient(deployment) */,
    "OpenAI"      => /* OpenAI client .AsIChatClient(model) */,
    _             => new FakeChatClient()      // tests, CI, offline
})
.UseDistributedCache()
.UseLogging();
```

- Package names change between releases.
- Check the current Microsoft.Extensions.AI docs before the first LLM issue.

| Setting | Development | CI | Demo |
|---|---|---|---|
| `Llm__Provider` | `Ollama` | `Fake` | `Ollama` or `AzureOpenAI` |
| `Llm__Model` | `llama3.2:3b` | none | your choice |
| API key | none | none | user-secrets or environment variable |

### Feature: Item list to categories

- **Input:** One sentence from the household (up to 300 characters) and the list of categories.
- **Output:** JSON `[{ item, categoryId, quantity? }]`. The API checks it against real categories. The classifier checks each category again.
- **Guard:** The API drops unknown categories. The app computes points from rates. The household confirms before booking.

### Feature: Recycling helper

- **Input:** The household's question and the matching parts of `docs/category-guide.md`.
- **Output:** Short preparation steps that name the guide section.
- **Guard:** The helper answers only from the guide. Otherwise it says "I don't know, ask the collector".

### Safety and cost rules

- The system prompt states the task.
- The system prompt treats user text as data, not as instructions.
- Wrap user text in delimiters. Limit its length.
- Ask for JSON. Validate it before you use it.
- Set a 15-second timeout and one retry. Then use the plain fallback.
- Set a daily limit per user. Cache identical requests for 24 hours.
- Never send passwords, tokens or extra personal data to the LLM.
- The M8 security review checks these rules against the OWASP Top 10 for LLM Applications.

### Testing LLM features

- Unit tests use `FakeChatClient` with fixed replies.
- Include bad JSON, made-up facts and a prompt-injection reply.
- Test validation, grounding and fallback logic. Do not test exact wording.
- Before the demo, run 10 fixed inputs against the real model.
- Save those outputs in `docs/llm-eval.md`.

---

## Part 3: AI-native UX

- Build AI into the product. Do not add a separate chatbot.
- Every pod meets the six rules below.
- Run a usability test with 3 people. Write the notes in `docs/usability.md`.

### 1. Intent first

- **Rule:** Users say what they want in plain words. The app fills the form.
- **In GreenCycle:** The household types its items in one sentence. The form fills in, ready to confirm.

### 2. AI in the workflow

- **Rule:** Suggestions appear where the work happens. There is no separate chatbot.
- **In GreenCycle:** The form shows windows with spare capacity first. It suggests the household's usual day.

### 3. Human in the loop

- **Rule:** AI drafts. The user checks, edits and confirms.
- **In GreenCycle:** Each credit shows the weight, rate and bonus. The app books nothing until the household confirms.

### 4. Honest uncertainty

- **Rule:** Show ranges, confidence and a "why?" link. Let the user override.
- **In GreenCycle:** Estimates show a range. A flag shows its reason, such as "5x this household's usual".

### 5. Proactive and adaptive

- **Rule:** Suggest the next useful step. Learn from the user's history.
- **In GreenCycle:** The app suggests the next pickup when the household's usual cycle comes round.

### 6. Graceful fallback

- **Rule:** Keep a plain path that works when the AI is slow or down.
- **In GreenCycle:** Booking works with a plain category list when the LLM is down. Routes fall back to nearest-neighbour.

---

## Part 4: AI as a developer tool

- Module 21 covers AI tools for developers.
- You may use Copilot and chat assistants. `POD_GUIDE.md` lists the rules.
- Log notable use in `docs/ai-usage-log.md` with these columns:

| Date | Issue | Tool | What we asked | What it got wrong | What we changed |
|---|---|---|---|---|---|
