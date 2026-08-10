# 🎭 Chalk Talk v2: "El Cliente Escéptico"
## Modernización de Base de Datos con IA — AWS Summit México 2026

**Speakers:** Miguel Salvador (SA → rol: Cliente/Tech Lead escéptico) & Mauro (SA → rol: Consultor AWS)  
**Formato:** Chalk Talk interactivo — simulación de consultoría  
**Duración:** 60 minutos  
**Nivel:** 200-300  
**Título:** "De SQL Server a PostgreSQL: Moderniza tu base de datos con IA y minimiza el downtime"

---

## 🎯 CONCEPTO

Miguel interpreta a un Tech Lead que tiene una app .NET legacy con SQL Server y necesita modernizar,
pero viene cargado de escepticismo real: miedo al downtime, desconfianza de que la IA toque su código,
presión del negocio vs. riesgo técnico. Mauro es el consultor que responde con calma, evidencia y demos.

La audiencia se identifica con Miguel. Las respuestas de Mauro son la parte educativa.
Las demos entran como "pruébamelo" — no como segmentos sueltos.

---

## 📋 TIMING GENERAL

| # | Bloque | Descripción | Duración | Acumulado |
|---|--------|-------------|----------|-----------|
| 1 | Apertura + setup del formato | Presentaciones, explicar la dinámica | 4 min | 0:04 |
| 2 | "Tengo un problema" | Miguel plantea su caso. Estadísticas de enganche | 5 min | 0:09 |
| 3 | Objeción 1: "¿IA convirtiendo mi BD?" | Transform para BD explicado + Demo video | 14 min | 0:23 |
| 4 | "¿Y el código de mi app?" | Mención de Transform + Kiro para revisión | 3 min | 0:26 |
| 5 | Objeción 2: "¿Y los datos? No puedo apagar" | Miguel toma el liderazgo. CDC/DMS + Demo video | 17 min | 0:43 |
| 6 | Objeción 3: "¿Y si todo explota?" | Miguel explica rollback desde su experiencia | 4 min | 0:47 |
| 7 | El "ajá" + resumen ejecutivo | Miguel se convence. Arquitectura completa | 4 min | 0:51 |
| 8 | Ruptura de cuarta pared + cierre | Salen del rol. Lecciones y mensaje final | 3 min | 0:54 |
| 9 | Q&A | Preguntas del público | 6 min | 1:00 |

---

## 🎬 GUION DETALLADO

---

### BLOQUE 1: Apertura + Setup (0:00 - 0:04)
**[MAURO entra al escenario primero. MIGUEL entra después, como llegando a una reunión.]**

**[MAURO - 0:00]**

> "¡Hola a todos! Bienvenidos. Mi nombre es Mauro, soy Solutions Architect en AWS. Hoy tenemos algo un poco diferente para ustedes."

> "En vez de una presentación tradicional, van a presentar algo que nos pasa seguido como SAs: una sesión de consultoría. Mi compañero Miguel — que también es SA — va a interpretar al cliente más difícil que me ha tocado..."

**[MIGUEL - 0:01]** *(entrando con actitud de "a ver, convénceme")*

> "Más difícil no... más realista. Hola a todos, soy Miguel Salvador, también Solutions Architect en AWS, pero hoy me pongo del otro lado de la mesa."

> "Voy a ser el Tech Lead que tiene una aplicación en producción, con una base de datos legacy que sabe que debería migrar... pero que tiene mil razones para no hacerlo. Y Mauro me va a tener que convencer."

**[MAURO - 0:02]**

> "Y esto es un Chalk Talk — así que ustedes no son espectadores, son parte de esto. Si en algún momento piensan 'yo tengo esa misma duda', levanten la mano, pregunten. Si Miguel no hace la pregunta que ustedes tienen, háganla ustedes."

**[MIGUEL - 0:03]**

> "De hecho les pido un favor: si sienten que Mauro me está vendiendo humo, háganme una seña. Necesito aliados aquí."

*(Risas del público)*

> "Ok, Mauro... empecemos."

---

### BLOQUE 2: "Tengo un problema" (0:04 - 0:09)

**[MIGUEL - 0:04]** *(modo "cliente contando su dolor")*

> "Mira Mauro, te cuento mi situación. Tengo una aplicación .NET que lleva años en producción. Es una bookstore — e-commerce, con carrito, órdenes, inventario, clientes. Es el core del negocio."

> "Corre sobre .NET 6 — que ya sé, ya no tiene soporte — y la base de datos es SQL Server. El equipo conoce SQL Server de memoria, pero el licenciamiento nos está matando. Mi gerente me pidió que evalúe mover a PostgreSQL."

**[MAURO - 0:05]**

> "Ok, entiendo. ¿Y cuál es el blocker? Porque la decisión de negocio ya está tomada..."

**[MIGUEL - 0:05]**

> "El blocker es que no sé cómo hacerlo sin romper todo. Entity Framework, queries específicas de SQL Server, tipos de datos... Y no puedo apagar la app. Tenemos clientes comprando 24/7. Mi jefe dijo 'máximo 30 minutos de downtime'. Treinta. Minutos."

*(Gira al público)*

> "¿A alguien aquí le suena familiar? ¿El jefe pidiendo lo imposible?"

*(Manos/risas)*

**[MAURO - 0:06]** *(NUEVO — antes de las estadísticas)*

> "Antes de hablar de cómo lo resolvemos — ¿por qué ahora? ¿Qué te está forzando a tomar esta decisión?"

**[MIGUEL - 0:06]**

> "Dos razones. La primera es costo — el licenciamiento de SQL Server nos está matando económicamente. La segunda, y más urgente para mi equipo de seguridad: corremos SQL Server 2019, y el Mainstream Support terminó en febrero de 2025. Ya estamos en Extended Support — sin nuevas funcionalidades, sin mejoras. Solo parches de seguridad. Y esos parches siguen saliendo — solo en 2026 tuvimos CVEs de Remote Code Execution y Elevation of Privilege. Mi CISO me tiene encima."

**[MAURO - 0:07]**

> "Eso es exactamente la conversación que vemos en el mercado. SQL Server 2016 y 2017 ya están completamente fuera de soporte. 2019 tiene hasta 2030 en Extended Support, pero ya estás pagando para mantener algo que no evoluciona. PostgreSQL — open source, sin licencias por core, con soporte activo — es la salida natural. Y hoy te voy a mostrar cómo hacerlo."

**[MAURO - 0:07]** *(continúa con estadísticas)*

> "Pero antes de darte la solución, déjame compartirte un dato que te va a doler un poco."

> "Según Gartner, el **83% de los proyectos de migración de datos fallan o exceden su presupuesto y timeline**. Y un estudio de Caylent con más de 300 líderes de IT encontró que **solo el 6%** completa sus migraciones complejas en tiempo."

**[MIGUEL - 0:07]** *(con sarcasmo ligero)*

> "Excelente, Mauro. Me estás diciendo que estadísticamente estoy condenado al fracaso. Gracias por la motivación."

*(Risas del público)*

**[MAURO - 0:08]** *(sonríe)*

> "No, te estoy diciendo que esas migraciones fallan porque se hacen de forma monolítica — todo de golpe, sin herramientas adecuadas. Lo que yo te voy a proponer es diferente."

**[MIGUEL - 0:08]**

> "Ok... te escucho. Pero te advierto: soy escéptico."

**[MAURO - 0:08]**

> "Perfecto. Los escépticos son mis clientes favoritos. Porque cuando se convencen, se convencen de verdad."

---

### BLOQUE 3: Objeción 1 — "¿IA convirtiendo mi base de datos?" (0:09 - 0:25)

**[MAURO - 0:09]**

> "Perfecto. Antes de hablar de cómo, déjame asegurarme que entendí bien lo que necesitas. Quieres hacer una modernización completa de SQL Server a Aurora PostgreSQL. ¿Correcto?"

**[MIGUEL - 0:09]**

> "Sí, exactamente."

**[MAURO - 0:09]** *(muestra el diagrama de 3 capas)*

> "Ok, perfecto. Eso incluye tres cosas: Uno — conversión de esquema: tablas, stored procedures a sintaxis de PostgreSQL. Dos — transformación del código de la aplicación para que se conecte a Aurora PostgreSQL. Y tres — migración de datos con el mínimo downtime posible. Estas son las tres capas. Hoy les mostramos cómo AWS resuelve las tres — con IA."

**[MIGUEL - 0:10]** *(escéptico)*

> "Mauro, mis stored procedures tienen lógica de negocio compleja. Usan GETUTCDATE(), DATEDIFF, TOP, variables de tabla... ¿Una IA va a entender eso y producir PL/pgSQL correcto?"

**[MAURO - 0:11]**

> "Justamente para eso está AWS Transform. Primero: Discovery y Assessment — reporte de complejidad por objeto. Segundo: Schema Conversion con Bedrock — T-SQL a PL/pgSQL. Tercero: Review con Human-in-the-Loop — action items para tu DBA. Nada se despliega sin aprobación."

**[MIGUEL - 0:11]**

> *(Gira al público)* "¿A cuántos les genera desconfianza que una IA convierta sus stored procedures de producción? Sean honestos."

*(Espera manos)*

> "¿Ven, Mauro? No soy solo yo."

**[MAURO - 0:13]**

> "Pregunta válida. Te explico cómo funciona Transform para SQL Server."

> "Primero: **Discovery y Assessment.** Transform se conecta a tu SQL Server, analiza todos los objetos — tablas, stored procedures, funciones, triggers — y te genera un reporte de complejidad. Te dice: 'estas 80 tablas se convierten automáticamente, estos 15 stored procedures necesitan revisión humana, estos 3 usan features de SQL Server que no tienen equivalente directo.'"

> "Segundo: **Schema Conversion.** Usa DMS Schema Conversion potenciado con IA generativa a través de Amazon Bedrock. Convierte T-SQL a PL/pgSQL, mapea tipos de datos, maneja identity columns, constraints, foreign keys."

> "Tercero: **Review con Human-in-the-Loop.** Cada objeto que Transform no puede convertir con 100% de confianza te lo marca como 'action item' para que tu DBA lo revise. No se despliega nada que no haya sido aprobado."

**[MIGUEL - 0:14]**

> "¿O sea que no es un 'confía y despliega'? Hay puntos de control."

**[MAURO - 0:14]**

> "Exacto. Es un flujo con checkpoints. Y te doy un ejemplo concreto de cómo convierte un stored procedure."

> "Imagínate un procedure que usa `TOP`, `DATEDIFF`, `GETUTCDATE()` — sintaxis 100% T-SQL. Transform lo convierte a una función PL/pgSQL con `LIMIT`, `EXTRACT`, `NOW()`. Cambia la firma, los parámetros, hasta las convenciones de naming. Y te muestra el antes y después para que valides."

**[MIGUEL - 0:15]**

> "Hmm. ¿Y qué pasa con los triggers? Los triggers en SQL Server y PostgreSQL funcionan bastante diferente."

**[MAURO - 0:15]**

> "Correcto. En SQL Server el trigger contiene la lógica directamente. En PostgreSQL necesitas una función separada y el trigger la invoca. Transform entiende esa diferencia estructural y genera ambas piezas: la función y el trigger que la llama."

**[MIGUEL - 0:16]**

> "Ok... ¿y esto funciona en la práctica o es solo bonito en documentación? Porque yo he visto herramientas de conversión que generan código que no compila."

**[MAURO - 0:16]**

> "Te doy números. En su primer año, Transform procesó más de **4.5 mil millones de líneas de código**, ahorró a los clientes **1.6 millones de horas** de trabajo manual. Y cuatro de cada cinco clientes regresan a hacer más proyectos. Si no funcionara, no regresarían."

> "Pero mira, no me creas a mí. Te lo muestro con TU base de datos."

---

#### 🎬 DEMO 1: Transform — SQL Server a PostgreSQL (0:16 - 0:24)

**[MAURO - 0:16]** *(abre el video)*

> "Esta es tu base de datos — Bob's Used Books. SQL Server con 9 tablas: Books, Orders, Customers, Shopping Cart, Offers, Addresses... relaciones, constraints, todo el paquete."

**[MIGUEL - 0:17]** *(observando)*

> "Sí, esa es mi BD. ¿Qué estamos viendo?"

**[MAURO - 0:17]** *(narrando el video)*

> "Aquí vemos Transform conectándose a tu SQL Server. Primero corre el Discovery — está analizando todos los objetos de la base..."

> "Mira el reporte de assessment: 9 tablas, constraints, indexes, foreign keys, identity columns... todo mapeado. Complejidad: baja a media para este caso."

*(Mientras el video avanza)*

> "Ahora arranca la Schema Conversion. Observa cómo transforma:"

> "- Los tipos `NVARCHAR` → `VARCHAR` en PostgreSQL"
> "- `IDENTITY` columns → `SERIAL`"
> "- `DATETIME` → `TIMESTAMP`"
> "- El `DECIMAL(18,2)` se mantiene igual — algunos tipos son compatibles directamente"
> "- Foreign keys mapeadas correctamente"

**[MIGUEL - 0:20]** *(interrumpiendo)*

> "¿Y el `RowVersion`? En SQL Server uso `timestamp`/`rowversion` para concurrencia optimista. ¿Eso existe en PostgreSQL?"

**[MAURO - 0:20]**

> "No existe nativo, pero Transform lo mapea a `BYTEA` en PostgreSQL y ajusta la lógica de concurrencia. Es uno de esos detalles que si lo haces manual te cuesta horas de investigación."

**[MIGUEL - 0:21]**

> "Ok... y veo que el schema ya está creado en PostgreSQL. Todas las tablas ahí. ¿Eso ya está listo para recibir datos?"

**[MAURO - 0:21]**

> "Exacto. Transform te deja el PostgreSQL con toda la estructura lista — tablas, constraints, indexes, todo. Es el target preparado para la migración de datos."

*(Al público)*

> "¿Alguien aquí ha convertido un schema de SQL Server a PostgreSQL manualmente? ¿Cuánto les tomó?"

*(Espera respuestas — "semanas", "un mes")*

> "Esto lo hizo Transform en minutos."

**[MIGUEL - 0:23]**

> "Ok Mauro, te concedo que la conversión de BD es impresionante. La estructura está lista en PostgreSQL."

> "Pero tengo una pregunta obvia..."

---

### BLOQUE 4: "¿Y el código de mi aplicación?" + Kiro (0:25 - 0:28)

**[MIGUEL - 0:25]**

> "Espera Mauro, antes de seguir. Mi base de datos ahora está en PostgreSQL. Pero mi aplicación .NET sigue hablando con SQL Server — Entity Framework, connection strings, todo eso. ¿Qué pasa con el código?"

**[MAURO - 0:25]**

> "Buena pregunta. Transform también se encarga de eso. Dentro del mismo flujo de modernización, transforma el código de tu app .NET: cambia el driver de Entity Framework de SQL Server a Npgsql, actualiza connection strings, adapta los mapeos de tipos de datos en el ORM. Te entrega una rama nueva en tu repositorio con el código transformado."

**[MIGUEL - 0:26]**

> "¿Pero quién revisa ese código? Porque no voy a deployar algo que generó una IA sin que mi equipo lo valide."

**[MAURO - 0:26]**

> "Por supuesto. Y aquí es donde entra **Kiro** — el IDE de AWS con IA integrada. Una vez que Transform genera la rama con el código transformado, tu equipo lo abre en Kiro y tiene un asistente de IA que entiende exactamente qué cambió y por qué."

> "Kiro te ayuda a: entender los cambios que hizo Transform, correr pruebas, detectar edge cases, y afinar lo que necesite ajuste manual. Es tu herramienta de revisión y validación post-transformación."

**[MIGUEL - 0:27]**

> "O sea: Transform hace el trabajo pesado de conversión, y Kiro es donde mi equipo revisa, prueba y afina."

**[MAURO - 0:27]**

> "Exacto. Pero hoy nos vamos a enfocar en la base de datos — que es donde está el desafío más grande. El código es importante pero Transform lo resuelve de forma bastante automatizada. La pregunta realmente difícil es otra..."

**[MIGUEL - 0:28]**

> "Los datos."

**[MAURO - 0:28]**

> "Los datos."

---

### BLOQUE 5: Objeción 2 — "¿Y los datos? No puedo apagar" (0:26 - 0:43)

**[MIGUEL - 0:26]**

> "Mi base de datos ahora tiene estructura en PostgreSQL gracias a Transform. Genial. ¿Pero mis datos? Tengo una base con años de información. Órdenes, clientes, inventario. No puedo simplemente hacer un dump y esperar que todo funcione."

> "Y ya te dije: mi jefe quiere máximo 30 minutos de downtime."

**[MAURO - 0:27]**

> "Entiendo. Y aquí es donde muchos se equivocan — piensan que mover datos es la parte fácil. Pero en producción, con la app corriendo, es el desafío más operativo de toda la migración."

**[MIGUEL - 0:27]**

> "Mira Mauro, justamente este tema lo conozco bien. He estado investigando cómo hacerlo y quiero validar contigo si mi entendimiento es correcto."

*(Gira al público — sutil cambio de dinámica)*

> "Les cuento, porque esto aplica para cualquiera que tenga una BD en producción que necesite migrar."

> "Hay dos escenarios claros:"

> "**Escenario 1:** Base de datos chica, puedes coordinar una ventana de mantenimiento. Haces dump, cargas en PostgreSQL, cambias el connection string, listo. Simple, lineal. Funciona para una demo o un ambiente no crítico."

> "**Escenario 2:** El mundo real. Base de datos grande, aplicación 24/7, SLA agresivo. Aquí no puedes darte el lujo de apagar horas."

*(Al público)*

> "¿Cuántos están en el escenario 2? ¿Base de datos que no puede parar?"

*(Espera manos — la mayoría)*

> "Eso pensé. Entonces necesitan entender **Change Data Capture**."

**[MAURO - 0:29]**

> "¿Cómo lo entiendes tú? Explícalo como lo explicarías a tu equipo."

**[MIGUEL - 0:29]** *(toma el whiteboard o señala un diagrama)*

> "Ok. CDC con AWS DMS funciona así — en tres fases:"

> "**Fase 1 — Full Load.** DMS toma una foto de toda tu base de SQL Server y la copia completa a PostgreSQL. Mientras tanto, tu aplicación sigue corriendo con normalidad sobre SQL Server. Tus clientes no se enteran de nada."

> "**Fase 2 — Replicación continua.** Una vez que la carga inicial termina, DMS empieza a leer el transaction log de SQL Server. Cada INSERT, UPDATE, DELETE que ocurre se replica automáticamente a PostgreSQL. En tiempo real. Latencia de segundos."

> "**Fase 3 — El switch.** Cuando confirmas que PostgreSQL está sincronizado — DMS te da métricas de lag — detienes la app, verificas cero pendientes, cambias el connection string, arrancas. Downtime real: segundos a minutos."

**[MAURO - 0:31]**

> "Exacto. Y lo elegante es que la Fase 2 puede durar lo que tú necesites — días, semanas. No hay prisa. CDC sigue replicando hasta que tú decidas hacer el corte."

**[MIGUEL - 0:31]** *(al público)*

> "¿Tiene sentido el concepto? ¿Alguna duda hasta aquí antes de que les muestre cómo se ve en la práctica?"

*(Pausa breve — si hay pregunta, Miguel o Mauro responden)*

> "Ok, déjenme mostrarles esto en acción. Lo montamos sobre la misma base que vimos antes."

---

#### 🎬 DEMO 2: CDC con DMS en acción (0:32 - 0:41)

**[MIGUEL - 0:32]** *(abre el video — ahora Miguel narra)*

> "Primer paso: habilitar CDC en SQL Server. En RDS esto es un stored procedure — `rds_cdc_enable_db`. No requiere reinicio, no impacta la aplicación."

> "Luego habilitamos el tracking en cada tabla individualmente. Books, Orders, Customers... las 9 tablas."

*(Señala el video)*

> "Aquí creamos la Replication Instance de DMS — piensen en ella como el orquestador que conecta ambas bases de datos."

**[MAURO - 0:34]**

> "Un detalle operativo que vale la pena mencionar: los Security Groups. La instancia de DMS necesita acceso de red hacia SQL Server en el puerto 1433 Y hacia PostgreSQL en el 5432. Si no configuras ambos..."

**[MIGUEL - 0:34]** *(sonriendo)*

> "Te quedas mirando un 'connection refused' por una hora preguntándote qué hiciste mal."

**[MAURO - 0:35]**

> "Nos pasó. Tres veces."

*(Risas)*

**[MIGUEL - 0:35]**

> "Ahora los endpoints. Source apuntando a SQL Server, target apuntando a PostgreSQL. Noten que en PostgreSQL usamos `sslmode=require` — siempre buenas prácticas de seguridad, incluso entre servicios dentro de la misma VPC."

> "La task de migración la configuramos como 'Migrate and replicate' — eso significa full load seguido de CDC continuo."

*(Señala las estadísticas en el video)*

> "Miren: 9 tablas, todas con status 'Table completed'. El full load terminó limpio."

> "Y ahora... la task dice 'Replication ongoing'. Eso significa que CDC está activo. Cualquier cambio en SQL Server se replica automáticamente."

> "Vamos a probarlo. En SQL Server actualizo el precio de un libro..."

*(Pausa)*

> "Y en PostgreSQL..."

*(Señala)*

> "Ahí está. El precio actualizado. En cuestión de segundos."

**[MAURO - 0:38]**

> "Eso es CDC en acción. Mientras tu app sigue corriendo, PostgreSQL se mantiene sincronizado."

**[MIGUEL - 0:38]** *(al público)*

> "Ahora, les comparto un par de lecciones aprendidas que nos costaron algunas noches..."

#I feel like these 2 foreign keys and sequences

> "**Foreign Keys:** DMS carga las tablas en orden alfabético, no respeta dependencias. Si PostgreSQL tiene foreign keys activas durante el full load, va a fallar cuando intente insertar un OrderItem antes que la Order. Solución: desactivas constraints durante la carga, los reactivas después."

> "**Sequences:** PostgreSQL usa sequences para auto-increment. Después del full load, las sequences siguen en 1. Hay que resetearlas al `MAX(id) + 1` de cada tabla. Si se te olvida, la primera inserción nueva va a chocar con un ID que ya existe."

*(Al público)*

> "¿A alguien más se le ocurre qué podría fallar en este proceso? Piensen como DBA paranoico."

*(Pausa — si alguien dice algo, validar: "exacto, buen punto" y responder brevemente)*

**[MAURO - 0:41]**

> "Estos son los detalles que hacen la diferencia entre una migración exitosa y una que se suma al 83% de fallos. La herramienta funciona — pero el conocimiento operativo es lo que la hace funcionar bien."

---

### BLOQUE 6: Objeción 3 — "¿Y si todo explota?" (0:43 - 0:47)

**[MIGUEL - 0:43]**

> "Ok. Supongamos que ya hice el full load, CDC está replicando, todo se ve bien. Llega el momento del switch. Cambio el connection string a PostgreSQL. La app arranca."

> "Pero a los 10 minutos algo falla — una query que se comporta diferente, un timeout, un edge case. ¿Qué hago?"

> "Les digo lo que haría yo como Tech Lead — y Mauro me corrige si me equivoco."

> "**Opción 1 — Rollback inmediato:** SQL Server sigue ahí con todos los datos hasta el momento del switch. Si falla rápido, revierto el connection string y estoy de vuelta en minutos. CDC no destruyó nada en el source."

> "**Opción 2 — Safety net extendido:** Antes del switch, configuro CDC en reversa — de PostgreSQL hacia SQL Server. Así, los datos nuevos que entren después del switch también se replican de vuelta. Tengo un paracaídas por días."

**[MAURO - 0:44]**

> "Perfecto. Y agrego un tercer punto: la validación ANTES del switch."

> "DMS tiene validación integrada — compara row por row entre source y target. Te reporta discrepancias antes de que toques nada."

> "Y mi recomendación: antes del switch real, apunta tu aplicación en modo read-only contra PostgreSQL. Valida que las queries responden correctamente, que los tiempos son aceptables. Haz un dry-run."

**[MIGUEL - 0:45]**

> "O sea que puedo tener PostgreSQL como un 'shadow database' por el tiempo que necesite. No hay prisa."

**[MAURO - 0:46]**

> "Exacto. CDC sigue replicando indefinidamente. El switch lo haces cuando TÚ estás listo, no cuando la herramienta te obliga."

**[MIGUEL - 0:46]** *(al público)*

> "¿Alguno de ustedes tiene una pregunta que no hayamos cubierto? ¿Algo que en su contexto particular sería diferente?"

*(Pausa para preguntas del público — si las hay, ambos responden brevemente)*

---

### BLOQUE 7: El "Ajá" + Resumen Ejecutivo (0:47 - 0:51)

**[MIGUEL - 0:47]**

> "Ok Mauro. Digamos que me convenciste — y subrayo el 'digamos'."

*(Sonríe)*

> "Si yo tuviera que ir con mi gerente y explicarle esto en 2 minutos... ¿cuál es el resumen?"

**[MAURO - 0:47]**

> "El resumen para tu CTO:"

> "**1. Transform moderniza tu base de datos en minutos** — convierte el schema completo de SQL Server a Aurora PostgreSQL: tablas, stored procedures, triggers, funciones. Con IA generativa y checkpoints de revisión humana."

> "**2. Transform también transforma tu código .NET** — y con Kiro, tu equipo revisa, prueba y afina los cambios antes de ir a producción."

> "**3. DMS con CDC te da la estrategia de pase a productivo sin downtime** — carga inicial completa, sincronización continua en tiempo real, y switch controlado cuando estés listo."

> "El resultado: dejas de pagar licenciamiento de SQL Server, estás sobre un motor open source, y lo hiciste sin el downtime que siempre paraliza estas decisiones."

**[MIGUEL - 0:49]**

> "¿Y cuánto tiempo toma todo el proceso? De punta a punta."

**[MAURO - 0:49]**

> "La transformación de código: horas, incluyendo revisión humana. El CDC: depende del volumen de datos. Para tu caso con una base mediana, el full load puede ser horas. CDC lo dejas corriendo días o semanas mientras validas. El switch: minutos."

> "Comparado con el approach tradicional de 3-6 meses con 83% de probabilidad de falla... es otro mundo."

**[MIGUEL - 0:50]**

> "Hmm. Ok. Te voy a hacer UNA última pregunta."

> "¿Funciona solo para SQL Server a PostgreSQL? Porque tengo un equipo en otra división con Oracle que también está sufriendo."

**[MAURO - 0:50]**

> "DMS soporta más de 20 combinaciones de source y target. Oracle a Aurora PostgreSQL, MySQL a otro motor, incluso MongoDB a DynamoDB. Y Transform sigue expandiendo las transformaciones soportadas. Lo que viste hoy es UN caso — la estrategia es la misma."

**[MIGUEL - 0:51]**

> "...Ok. Me convenciste."

*(Pausa)*

> "Pero si algo falla a las 3am, te voy a llamar a ti."

**[MAURO - 0:51]** *(riendo)*

> "Para eso existe el soporte Enterprise."

*(Risas del público)*

---

### BLOQUE 8: Ruptura de Cuarta Pared + Cierre (0:51 - 0:54)

**[MIGUEL - 0:51]** *(cambia de tono, sale del personaje)*

> "Ok amigos, rompemos el personaje."

> "Todo lo que vieron hoy — las objeciones, las dudas — son reales. Son las preguntas que recibimos de clientes cada semana. Las pusimos en formato de conversación porque creemos que es más útil que 40 slides."

**[MAURO - 0:52]**

> "1. **AWS Transform** nos modernizó la base de datos: schema completo de SQL Server a Aurora PostgreSQL — stored procedures, triggers, funciones, tablas. En minutos, no meses. Y también transformó el código .NET de la aplicación."

> "2. **Kiro** le da a tu equipo de desarrollo el espacio para revisar, probar y afinar el código transformado con asistencia de IA."

> "3. **AWS DMS con CDC** nos dio la estrategia de pase a productivo: carga inicial + sincronización continua, para minimizar el downtime al momento del switch."

> "4. Todo esto sobre una aplicación real — no un Hello World — con relaciones, constraints, la complejidad del mundo real."

**[MIGUEL - 0:53]**

> "La lección que nos gustaría que se lleven:"

> "¿Se acuerdan del 83% de fallas que mencionamos al inicio? Esas migraciones fallan porque se hacen como un big bang — sin herramientas, sin estrategia incremental, sin safety net."

> "Lo que mostramos hoy es el approach opuesto: progresivo, asistido por IA, con validación en cada paso, y con la posibilidad de rollback."

> "No tienen que ser parte de ese 83%. La modernización de base de datos dejó de ser un proyecto de 6 meses que da miedo. Es manejable, predecible, y seguro."

**[MAURO - 0:53]**

> "Y si algo de lo que vieron hoy les resuena para su caso particular, búsquennos. Somos Solutions Architects — esto es literalmente lo que hacemos: ayudarles a diseñar la estrategia correcta para su contexto."

**[MIGUEL - 0:54]**

> "Y recuerden: la IA no reemplaza a su equipo. La IA elimina el trabajo mecánico para que ustedes se enfoquen en las decisiones de arquitectura que realmente importan."

---

### BLOQUE 9: Q&A (0:54 - 1:00)

**[MIGUEL - 0:54]**

> "Nos quedan unos buenos minutos para preguntas. Y aquí ya no hay personajes — somos dos SAs que armaron esto y queremos ayudarlos. ¿Quién arranca?"

**Preguntas anticipadas y respuestas:**

**P: ¿Transform soporta stored procedures?**
> MAURO: "Hoy Transform se enfoca en el application code — el ORM y la capa de datos. Para stored procedures está AWS SCT (Schema Conversion Tool) que convierte procedimientos entre motores. Son herramientas complementarias."

**P: ¿Cuánto cuesta DMS?**
> MAURO: "Cobras por la instancia de replicación — similar a una EC2. Una t3.medium cuesta centavos por hora. Lo pagas solo durante la migración. Una vez que haces el switch, lo eliminas."

**P: ¿Y si tengo triggers en SQL Server?**
> MAURO: "DMS captura el RESULTADO del trigger, no el trigger en sí. En PostgreSQL tendrías que recrear esa lógica — como triggers PG o en tu application layer."
> MIGUEL: "Ese es un buen punto para evaluar en el assessment si vale la pena mover lógica de la base al código."

**P: ¿Qué pasa con los stored procedures y la lógica de negocio en la BD?**
> MIGUEL: "Aprovecho esa pregunta para un consejo de arquitectura: si tu lógica de negocio vive en stored procedures, este es el momento ideal para decidir si la mueves al application layer. La migración es una oportunidad de modernización, no solo de cambio de motor."

**P: ¿Funciona con bases de datos on-premises?**
> MAURO: "Sí. DMS puede conectarse a fuentes on-premises mediante VPN o Direct Connect. Transform analiza el código donde sea que esté — local, en un repo, en la nube."

---

**[MIGUEL - 1:00]**

> "¡Muchas gracias por ser parte de esta sesión! Recuerden: ese 83% es solo una estadística si ustedes deciden que lo sea. Los esperamos en el booth de AWS si quieren profundizar en su caso."

**[MAURO - 1:00]**

> "¡Gracias a todos! Fue un placer. No olviden la encuesta de la sesión. ¡Disfruten el Summit!"

---

## 🎯 NOTAS DE DIRECCIÓN ESCÉNICA

### Para Miguel (El Escéptico)
- **No actúes** — sé tú mismo con las dudas que un cliente real tendría
- Las objeciones deben sonar genuinas, no sarcásticas ni agresivas
- El arco emocional: empieza desconfiado → sorprendido por la conversión de BD → aún escéptico con datos → convencido gradualmente → acepta al final
- Cuando gires al público, hazlo como buscando complicidad: "¿A ustedes les pasa esto también?"
- El humor viene del contraste entre tu escepticismo y la evidencia de Mauro — no de chistes forzados
- Las preguntas técnicas deben ser de DBA/infra: stored procedures, triggers, foreign keys, sequences, RowVersion — no de desarrollador

### Para Mauro (El Consultor)
- **Nunca te ofendas** con las objeciones — siempre responde con calma y evidencia
- Tu frase clave es: "No me creas a mí. Te lo muestro."
- Cuando muestres la demo de Transform (BD), TOMA TU TIEMPO — es tu momento de brillar. Señala los objetos convertidos, explica las decisiones de mapeo
- En la demo de CDC, enfatiza los detalles operativos (Security Groups, sequences, FK) — eso demuestra experiencia real
- Si Miguel interrumpe durante la demo con una pregunta técnica, pausa el video y responde. Eso lo hace más real
- La honestidad gana más que la perfección: admitir el error de Security Groups humaniza

### Dinámica entre ambos
- **Bloques 1-3:** Mauro lidera la explicación y demo de Transform. Miguel interrumpe con preguntas técnicas de DBA que agregan profundidad
- **Bloque 4:** Transición natural — Miguel pregunta sobre el código, Mauro responde brevemente
- **Bloques 5-6:** Miguel toma el liderazgo. Explica CDC, narra la demo, comparte lecciones aprendidas. Mauro complementa con detalles puntuales
- **Bloque 7:** Vuelven al ping-pong para el resumen ejecutivo
- El cambio de liderazgo es sutil: Miguel dice "este tema lo conozco bien" y naturalmente toma la voz
- Las demos son el momento de cada uno: Mauro narra Transform, Miguel narra CDC
- Nunca hablen más de 2 minutos seguidos sin que el otro intervenga (excepto durante las demos narradas)

### Involucramiento del público
- **Minuto 5:** "¿A alguien le suena familiar?" (pregunta fácil, solo levantar mano)
- **Minuto 11:** "¿A cuántos les incomoda que IA convierta sus stored procedures?" (genera comunidad)
- **Minuto 21:** "¿Alguien ha convertido un schema manualmente? ¿Cuánto tomó?" (dato comparativo)
- **Minuto 28:** "¿Cuántos están en el escenario 2 — BD que no puede parar?" (casi todos levantan)
- **Minuto 31:** "¿Tiene sentido el concepto? ¿Alguna duda antes de la demo?" (checkpoint)
- **Minuto 40:** "¿Qué más podría fallar? Piensen como DBA paranoico." (invita a participar activamente)
- **Minuto 46:** "¿Alguna pregunta que no hayamos cubierto?" (abre a participación real)
- **Minuto 54-60:** Q&A abierto con 6 minutos dedicados
- Las preguntas al público son para GENERAR IDENTIFICACIÓN, no para exponer a nadie

---

## 📊 ESTADÍSTICAS CITABLES

| Dato | Fuente | Uso en la charla |
|------|--------|-----------------|
| 83% de migraciones de datos fallan o exceden presupuesto/timeline | Gartner | Enganche al inicio + cierre |
| Solo 6% completan migraciones complejas en tiempo | Caylent (AWS Premier Partner, 300+ IT leaders, 2025) | Enganche al inicio |
| 46% experimentó +5 horas de downtime no planificado | Caylent Survey | Opcional para reforzar |
| 4.5B líneas de código procesadas, 1.6M horas ahorradas | AWS Transform Blog oficial (Mayo 2026) | Cuando Mauro presenta Transform |
| 4 de 5 clientes regresan a hacer más proyectos | AWS Transform Blog oficial | Credibilidad de Transform |
| 70% de las transformaciones organizacionales fallan | McKinsey | Alternativa al dato de Gartner si prefieren |

**Nota:** Los datos de Gartner y Caylent son públicos y citables. El blog de AWS Transform es de Mayo 2026, escrito por Dr. Asa Kalavade (VP de Transform).

---

## 🎯 ARCO NARRATIVO (STORYTELLING)

```
INICIO (Gancho):     "83% fallan" → la audiencia piensa "yo podría ser parte de eso"
                            ↓
FASE 1 (BD):         Miguel objeta → Mauro demuestra Transform convirtiendo el schema
                            ↓
PUENTE (App):        "¿Y el código?" → Transform + Kiro (breve, no es el foco)
                            ↓
FASE 2 (Datos):      "¿Cómo paso los datos sin downtime?" → CDC/DMS en acción
                            ↓
CLIMAX:              Miguel se convence — "Ok, me convenciste"
                            ↓
CIERRE (Callback):   "No tienen que ser parte de ese 83%"
```

El arco funciona porque:
1. Abres con MIEDO (dato duro de falla)
2. Generas TENSIÓN (escepticismo de Miguel = escepticismo del público)
3. Resuelves la BD primero (el público de esta charla es de BD/infra)
4. Mencionas el código brevemente (para no dejar cabos sueltos)
5. Resuelves el pase a productivo con CDC (el cierre operativo)
6. Cierras con EMPODERAMIENTO (ustedes pueden evitarlo)

---

## ✅ CHECKLIST PRE-EVENTO

- [ ] Videos probados y funcionando offline
- [ ] Ambos ensayaron el diálogo al menos 2 veces (no memorizar, naturalizar)
- [ ] Definido quién controla el video/slides (sugerencia: Mauro)
- [ ] Laptop con adaptador HDMI/USB-C
- [ ] Backup de videos en USB
- [ ] Screenshots como fallback si video no carga
- [ ] Whiteboard/marcadores disponibles para diagrama de CDC
- [ ] Micrófono probado con ambos speakers
- [ ] Timer visible para control de tiempo
- [ ] Agua para ambos
- [ ] Acuerdo sobre la "señal" si un bloque se está pasando de tiempo
