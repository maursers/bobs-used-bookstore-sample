# 🎭 Chalk Talk v2: "The Skeptical Client"
## Database Modernization with AI — AWS Summit Mexico 2026

**Speakers:** Miguel Salvador (SA → role: Skeptical Client/Tech Lead) & Mauro (SA → role: AWS Consultant)  
**Format:** Interactive Chalk Talk — consulting simulation  
**Duration:** 60 minutes  
**Level:** 200-300  
**Title:** "From SQL Server to PostgreSQL: Modernize Your Database with AI and Minimize Downtime"

---

## 🎯 CONCEPT

Miguel plays a Tech Lead who has a legacy .NET app with SQL Server and needs to modernize,
but comes loaded with real skepticism: fear of downtime, distrust of AI touching his code,
business pressure vs. technical risk. Mauro is the consultant who responds with calm, evidence, and demos.

The audience identifies with Miguel. Mauro's responses are the educational content.
Demos come in as "prove it to me" — not standalone segments.

---

## 📋 GENERAL TIMING

| # | Block | Description | Duration | Cumulative |
|---|-------|-------------|----------|------------|
| 1 | Opening + format setup | Introductions, explain the dynamic | 4 min | 0:04 |
| 2 | "I have a problem" | Miguel presents his case. Statistics | 5 min | 0:09 |
| 3 | Objection 1: "AI converting my DB?" | Transform + VIDEO 1 + VIDEO 2 | 16 min | 0:25 |
| 4 | "What about my app code?" | VIDEO 3 GitHub PR | 3 min | 0:28 |
| 5 | Objection 2: "What about the data? I can't shut down" | Miguel leads. CDC/DMS | 15 min | 0:43 |
| 6 | Objection 3: "What if everything blows up?" | Rollback strategy | 4 min | 0:47 |
| 7 | The "aha" + executive summary | Miguel is convinced | 4 min | 0:51 |
| 8 | Breaking the fourth wall + closing | Lessons and final message | 3 min | 0:54 |
| 9 | Q&A | Audience questions | 6 min | 1:00 |

> **VIDEO CUES:** VIDEO 1 (Discovery & Assessment) drops in Block 3 ~min 12. VIDEO 2 (GenAI stored procs) ~min 16. VIDEO 3 (GitHub PR) in Block 4.

---

## 🎬 DETAILED SCRIPT

---

### BLOCK 1: Opening + Setup (0:00 - 0:04)

**[MAURO enters the stage first. MIGUEL enters after, as if arriving at a meeting.]**

**[MAURO - 0:00]**

> "Hey everyone! Welcome. My name is Mauro, I'm a Solutions Architect at AWS. Today we have something a little different for you."

> "Instead of a traditional presentation, we're going to present something that happens to us often as SAs: a consulting session. My colleague Miguel — who is also an SA — is going to play the most difficult client I've ever had..."

**[MIGUEL - 0:01]** *(entering with an "convince me" attitude)*

> "Not difficult... realistic. Hey everyone, I'm Miguel Salvador, also a Solutions Architect at AWS, but today I'm on the other side of the table."

> "I'm going to be the Tech Lead who has an application in production, with a legacy database that he knows he should modernize... but has a thousand reasons not to. And Mauro is going to have to convince me."

**[MAURO - 0:02]**

> "And this is a Chalk Talk — so you're not spectators, you're part of this. If at any point you think 'I have that same question,' raise your hand, ask. If Miguel doesn't ask the question you have, you ask it."

**[MIGUEL - 0:03]**

> "Actually, I'd like to ask you a favor: if you feel Mauro is selling me snake oil, give me a signal. I need allies here."

*(Audience laughter)*

> "Ok, Mauro... let's go."

---

### BLOCK 2: "I Have a Problem" (0:04 - 0:09)

**[MIGUEL - 0:04]** *("client sharing his pain" mode)*

> "Look Mauro, let me tell you my situation. I have a .NET application that's been in production for years. It's a bookstore — e-commerce, with cart, orders, inventory, customers. It's the core of the business."

> "It runs on .NET 6 — which I know, already out of support — and the database is SQL Server. The team knows SQL Server by heart, but the licensing is killing us. My manager asked me to evaluate moving to PostgreSQL."

**[MAURO - 0:05]**

> "Ok, I understand. And what's the blocker? Because the business decision is already made..."

**[MIGUEL - 0:05]**

> "The blocker is that I don't know how to do it without breaking everything. Entity Framework, SQL Server-specific queries, data types... And I can't shut down the app. We have customers buying 24/7. My boss said 'maximum 30 minutes of downtime.' Thirty. Minutes."

*(Turns to audience)*

> "Does this sound familiar to anyone? The boss asking for the impossible?"

*(Hands/laughter)*

**[MAURO - 0:06]** *(NEW — before the statistics)*

> "Before we talk about how we solve it — why now? What's forcing you to make this decision?"

**[MIGUEL - 0:06]**

> "Two reasons. The first is cost — SQL Server licensing is killing us financially. The second, and more urgent for my security team: we're running SQL Server 2019, and Mainstream Support ended in February 2025. We're already on Extended Support — no new features, no improvements. Just security patches. And those patches keep coming — in 2026 alone we had Remote Code Execution and Elevation of Privilege CVEs. My CISO is all over me."

**[MAURO - 0:07]**

> "That's exactly the conversation we see in the market. SQL Server 2016 and 2017 are completely out of support. 2019 has until 2030 on Extended Support, but you're already paying to maintain something that isn't evolving. PostgreSQL — open source, no per-core licenses, with active support — is the natural exit. And today I'm going to show you how to do it."

**[MAURO - 0:07]** *(continues with statistics)*

> "But before I give you the solution, let me share a data point that's going to hurt a little."

> "According to Gartner, **83% of data migration projects fail or significantly exceed their budgets and timelines**. And a recent study by Caylent with over 300 IT leaders found that **only 6%** complete their complex migrations on time."

**[MIGUEL - 0:07]** *(with slight sarcasm)*

> "Excellent, Mauro. You're telling me that statistically I'm doomed to fail. Thanks for the motivation."

*(Audience laughter)*

**[MAURO - 0:08]** *(smiles)*

> "No, I'm telling you those migrations fail because they're done monolithically — everything at once, without adequate tools. What I'm going to propose is different."

**[MIGUEL - 0:08]**

> "Ok... I'm listening. But I'm warning you: I'm skeptical."

**[MAURO - 0:08]**

> "Perfect. Skeptics are my favorite clients. Because when they're convinced, they're truly convinced."

---

### BLOCK 3: Objection 1 — "AI Converting My Database?" (0:09 - 0:25)

**[MAURO - 0:09]**

> "Perfect. Before we talk about how, let me make sure I understood correctly what you need. You want a complete database modernization from SQL Server to Aurora PostgreSQL. Correct?"

**[MIGUEL - 0:09]**

> "Yes, exactly."

**[MAURO - 0:09]** *(shows the 3-layer diagram)*

> "Ok, perfect. That includes three things: One — schema conversion: tables, stored procedures to PostgreSQL syntax. Two — application code transformation so it connects to Aurora PostgreSQL. And three — data migration with minimal downtime. These are the three layers. Today we show you how AWS solves all three — with AI."

**[MIGUEL - 0:10]** *(skeptical)*

> "Mauro, my stored procedures have complex business logic. They use GETUTCDATE(), DATEDIFF, TOP, table variables... Is an AI going to understand that and produce correct PL/pgSQL?"

**[MAURO - 0:11]**

> "That's exactly what AWS Transform is for. First: Discovery and Assessment — Transform connects to your SQL Server and scans every database object: tables, stored procedures, data types. It builds a complexity report that tells you what can be converted automatically with AI and where you need human review. Second: Schema Conversion with Bedrock — T-SQL to PL/pgSQL. Third: Review with Human-in-the-Loop — action items for your DBA. Nothing gets deployed without approval."

**[MIGUEL - 0:11]**

> *(Turns to audience)* "How many of you are uncomfortable with an AI converting your production stored procedures? Be honest."

*(Waits for hands)*

> "See, Mauro? It's not just me."

**[MAURO - 0:13]**

> "Valid question — and it's the most important one in this session. This is not a 'trust and deploy' situation — there are checkpoints at every step. First it shows you exactly what it can and can't convert automatically. What it can't convert, it marks clearly for your team to review. And nothing — absolutely nothing — gets deployed without your approval. Want to see it? We ran it this week."

---

> ▶ **VIDEO 1: Discovery & Assessment (~3 min)**  
> *Worklog visible: Secrets Manager → database found → DMS project created → GenAI enabled*

**[MAURO — narrating over the video]**

> "This is the real-time worklog. Transform connected to Secrets Manager, found BobsBookstore, created the DMS project, enabled GenAI — automatically. Normally that's 45 minutes of clicks. It did it in 8 minutes."

> "37 objects, 84% automated — 37.8 of 45 estimated hours. And look: dbo.GetTopSellingBooks. Stored procedure. 7.5 hours of complexity. Exactly what your DBA said would take months."

> ⏸ **PAUSE VIDEO 1**

---

**[MIGUEL - 0:16]**

> "The numbers are interesting. But I want to see the stored procedure before and after."

**[MAURO - 0:16]**

> "Take a look."

---

> ▶ **VIDEO 2: GenAI Schema Conversion (~3-4 min)**  
> *Shows stored procedures failing rule engine → GenAI toggle → Action Item 3077 → before/after comparison*

**[MIGUEL — narrating over the video]**

> "The tables — automatic conversion. But GetTopSellingBooks, GetRecentOrders, UpdateBookInventory — all fail the rule engine. TOP, DATEDIFF, @@ROWCOUNT, RAISERROR — SQL Server-specific syntax."

> "Now I activate 'Convert with Generative AI.' Transform passes the code to Bedrock — with obfuscated identifiers. Bedrock understands and generates the PostgreSQL equivalent."

**[MAURO — pointing]**

> "Notice what it says afterwards. It doesn't mark it as fixed."

**[MIGUEL — reading]**

> "Action Item 3077: 'This conversion uses ML models that generate predictions based on patterns in the data.'"

> "Probabilistic. It probably did it right. But I don't deploy 'probably' in production. I run the converted stored procedure against Aurora. I run the same one against SQL Server. Same input — same result. It works. But I verified it."

> ⏸ **PAUSE VIDEO 2**

---

**[MAURO + MIGUEL — together]**

> "Test your code."

---

### BLOCK 4: "What About My App Code?" (0:25 - 0:28)

**[MIGUEL - 0:25]**

> "Good. The DB is converted. But my .NET app still has SQL Server hardcoded. If I deploy now, it crashes."

**[MAURO - 0:25]**

> "Exactly. The most common mistake. Transform solved that too."

---

> ▶ **VIDEO 3: GitHub Pull Request (~2 min)**  
> *Browse aws-transform/main branch PR — scroll through 6 code changes*

**[MAURO — narrating]**

> "Transform analyzed the entire C# codebase of Bob's Bookstore. Six automatic changes: (1) EF Core provider to Npgsql, (2) UseSqlServer to UseNpgsql in ServicesSetup.cs, (3) connection strings updated in appsettings, (4) Secrets Manager rewritten with NpgsqlConnectionStringBuilder, (5) SqlException to NpgsqlException, (6) RowVersion reconfigured with PostgreSQL's xmin across all 9 entity types. It opened a pull request on GitHub."

> ⏸ **PAUSE VIDEO 3**

---

**[MAURO + MIGUEL — together]**

> "The cutover strategy is a pull request."

---

### BLOCK 5: Objection 2 — "What About the Data? I Can't Shut Down" (0:28 - 0:43)

**[MIGUEL - 0:28]**

> "The DB has its structure in PostgreSQL. But my data? Years of information — orders, customers, inventory. I can't just do a dump. And I need maximum 30 minutes of downtime."

**[MAURO - 0:28]**

> "That's what AWS DMS is for. Two phases: Full load (copies all historical data while the app keeps running) and CDC (Change Data Capture — replicates every INSERT, UPDATE, DELETE in real time)."

**[MIGUEL - 0:31]** *(takes the lead)*

> "CDC in SQL Server: you enable the agent, enable CDC on the database and on the tables. The LSN — Log Sequence Number — is the mechanism DMS uses to track which changes it's already replicated."

**[MAURO - 0:32]**

> "Exactly. And when CDC lag is zero — Aurora completely synchronized — you do the switch. Maintenance mode, CDC drains the last changes, you switch the connection string."

**[MIGUEL - 0:33]**

> "So the actual downtime is... changing an environment variable."

**[MAURO]**

> "And restarting the process. 2 to 5 minutes."

**[MIGUEL - 0:34]**

> "Wait. 2 to 5 minutes? My boss said 30. That's much better than what I expected."

*(Turns to audience)*

> "How many of you are in Scenario 2? Critical application, production data, can't shut down. Raise your hand."

*(Majority of hands)*

> "Exactly. The answer is CDC + DMS."

---

### BLOCK 6: Objection 3 — "What If Everything Blows Up?" (0:43 - 0:47)

**[MIGUEL - 0:43]**

> "I do the switch and something goes wrong. What do I do?"

**[MAURO - 0:43]**

> "Rollback. You switch the connection string back to SQL Server and restart. CDC keeps running — SQL Server is the source of truth until you deactivate it."

**[MIGUEL - 0:44]**

> "So the rollback is... changing an environment variable."

**[MAURO]**

> "Exactly."

**[MIGUEL - 0:45]**

> "That completely changes the risk calculation."

*(Turns to audience)*

> "The rollback isn't an emergency plan — it's part of the migration design."

---

### BLOCK 7: The "Aha" + Executive Summary (0:47 - 0:51)

**[MIGUEL - 0:47]** *(pause — processing)*

> "Ok, Mauro. You convinced me. Not completely — I need my own PoC — but the logic makes sense."

**[MAURO - 0:47]**

> "Good. The summary: One — Transform converts the schema with AI, stored procedures with Bedrock + human-in-the-loop. Two — DMS full load + CDC, Aurora always synchronized. Three — Transform updates the .NET code, pull request on GitHub. Four — you switch the connection string, 2 to 5 minutes, rollback in seconds."

**[MIGUEL - 0:49]**

> "And the SQL Server licensing disappears."

**[MAURO]**

> "PostgreSQL is open source. No per-core licenses."

*(Miguel to audience)*

**[MIGUEL - 0:50]**

> "You don't have to be part of that 83% of failed migrations. The tools exist."

---

### BLOCK 8: Breaking the Fourth Wall + Closing (0:51 - 0:54)

**[Both drop the roles.]**

**[MAURO - 0:51]**

> "Ok, we're out of character."

**[MIGUEL - 0:51]**

> "Three lessons: One — the fear of migrating is normal, but it has a technical solution. Two — don't migrate everything at once, pilot it. Three — the rollback isn't plan B, it's part of the design."

**[MAURO - 0:52]**

> "The services you saw — AWS Transform, DMS Schema Conversion with GenAI, AWS DMS with CDC — are available today."

**[MAURO - 0:53]**

> "The DMA team can help you with an assessment and design the plan. It's the fastest path to a migration project with a defined budget."

**[MAURO + MIGUEL]**

> "Thank you."

---

### BLOCK 9: Q&A (0:54 - 1:00)

| Question | Recommended Answer |
|---|---|
| "My stored procedures are VERY complex" | Transform + DMS SC with GenAI handles MERGE, cursors, dynamic SQL, linked servers. The ones it can't convert are marked as action items — it never deploys without approval. |
| "How long does it actually take?" | BobsBookstore: days. Enterprise DB with 500+ stored procedures: weeks. 84% of the effort is automated by the agent. |
| "What if I use Oracle or Sybase?" | DMS Schema Conversion supports Oracle, SQL Server, SAP ASE (Sybase) to Aurora PostgreSQL — all with GenAI. Same flow. |
| "What about large data? TBs of data?" | DMS is designed for that. Full load can take hours/days — CDC guarantees zero data loss during that time. |

---

## 📊 SQL Server EOL Reference

| Version | Mainstream Support ended | Extended Support ends | Status |
|---|---|---|---|
| SQL Server 2016 | Jul 13, 2021 | Jul 14, 2026 | OUT OF SUPPORT |
| SQL Server 2017 | Oct 11, 2022 | Oct 12, 2027 | Extended Support only |
| **SQL Server 2019 (Bob's Bookstore)** | **Feb 28, 2025** | **Jan 8, 2030** | **EXTENDED SUPPORT — no new features** |
| SQL Server 2022 | Jan 11, 2028 | Jan 11, 2033 | Current / Mainstream |

**2026 CVEs on SQL Server 2019:** CVE-2026-40370 (Remote Code Execution), CVE-2026-32167 and CVE-2026-32176 (Elevation of Privilege).

---

## 📊 CITABLE STATISTICS

| Data Point | Source |
|------|--------|
| 83% of migrations fail or exceed budget | Gartner |
| Only 6% complete complex migrations on time | Caylent (300+ IT leaders, 2025) |
| 4.5B lines of code processed, 1.6M hours saved | AWS Transform Blog (May 2026) |
| 4 of 5 customers return for more projects | AWS Transform Blog |

---

## ✅ PRE-EVENT CHECKLIST

- [ ] Videos 1, 2, and 3 tested and working offline
- [ ] Both rehearsed the dialogue at least 2 times
- [ ] Defined who controls the videos (suggestion: Mauro)
- [ ] Laptop with HDMI/USB-C adapter
- [ ] Backup of videos on USB
- [ ] Screenshots as fallback if video doesn't load
- [ ] Microphone tested with both speakers
- [ ] Visible timer for time control

---

*Script v2.1 — Updated August 9, 2026 | AWS Summit CDMX 2026 | Mauro Serrano & Miguel Salvador*
