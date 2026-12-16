using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyWorkout.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreExercises : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 1,
                column: "Source",
                value: "https://www.strengthlog.com/bench-press/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 2,
                column: "Source",
                value: "https://www.strengthlog.com/dumbbell-incline-press/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 3,
                column: "Source",
                value: "https://www.strengthlog.com/push-up/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 4,
                column: "Source",
                value: "https://www.strengthlog.com/bar-dip/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 5,
                column: "Source",
                value: "https://www.strengthlog.com/barbell-lying-triceps-extension/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 6,
                column: "Source",
                value: "https://www.strengthlog.com/squat/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 7,
                column: "Source",
                value: "https://www.strengthlog.com/romanian-deadlift/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 8,
                column: "Source",
                value: "https://www.strengthlog.com/dumbbell-lunge/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 9,
                column: "Source",
                value: "https://www.strengthlog.com/deadlift/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 10,
                column: "Source",
                value: "https://www.strengthlog.com/pull-up/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 11,
                column: "Source",
                value: "https://www.strengthlog.com/barbell-row/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 12,
                column: "Source",
                value: "https://www.strengthlog.com/lat-pulldown-with-pronated-grip/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 13,
                column: "Source",
                value: "https://www.strengthlog.com/overhead-press/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 14,
                column: "Source",
                value: "https://www.strengthlog.com/dumbbell-lateral-raise/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 15,
                column: "Source",
                value: "https://www.strengthlog.com/dumbbell-curl/");

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 16,
                column: "Source",
                value: "https://www.strengthlog.com/crunch/");

            migrationBuilder.InsertData(
                table: "Exercises",
                columns: new[] { "Id", "Description", "Difficulty", "Equipment", "MuscleGroup", "Name", "Rating", "Source" },
                values: new object[,]
                {
                    { 17, "Lavice skloněná asi na 30 až 45 stupňů. Činku spouštěj k horní části hrudníku a vytlač ji zpět nad ramena.", "Mírně pokročilý", "Velká činka", "Hrudník", "Bench press na šikmé lavici", null, "https://www.strengthlog.com/incline-bench-press/" },
                    { 18, "Leh na lavici skloněné hlavou dolů, nohy zaháknuté. Činku spouštěj ke spodní části hrudníku a vytlač ji zpět.", "Mírně pokročilý", "Velká činka", "Hrudník", "Bench press na negativní lavici", null, "https://www.strengthlog.com/decline-bench-press/" },
                    { 19, "Leh na rovné lavici, jednoručky nad hrudníkem. Spouštěj je po stranách hrudníku a tlač je zpět nahoru.", "Začátečník", "Jednoručky", "Hrudník", "Tlaky s jednoručkami na rovné lavici", null, "https://www.strengthlog.com/dumbbell-chest-press/" },
                    { 20, "Leh na rovné lavici, paže nad hrudníkem a lokty lehce pokrčené. Rozpaž do stran, dokud cítíš protažení hrudníku, a stejnou cestou paže vrať.", "Začátečník", "Jednoručky", "Hrudník", "Rozpažování s jednoručkami", null, "https://www.strengthlog.com/dumbbell-chest-fly/" },
                    { 21, "Leh na lavici, jednoručku drž oběma rukama nad hrudníkem. S mírně pokrčenými lokty ji spouštěj obloukem za hlavu a vrať zpět nad hrudník.", "Mírně pokročilý", "Jednoručky", "Hrudník", "Přetahování s jednoručkou", null, "https://www.strengthlog.com/dumbbell-pullover/" },
                    { 22, "Vsedě na stroji, předloktí nebo dlaně na madlech. Přitáhni madla před hrudník a pomalu je pusť zpět do stran.", "Začátečník", "Stroj", "Hrudník", "Peck-deck", null, "https://www.strengthlog.com/pec-deck/" },
                    { 23, "Vsedě, záda opřená, madla ve výšce hrudníku. Vytlač madla vpřed do propnutých paží a kontrolovaně je vrať.", "Začátečník", "Stroj", "Hrudník", "Tlaky na hrudním stroji", null, "https://www.strengthlog.com/machine-chest-press/" },
                    { 24, "Stoj mezi kladkami v mírném výkroku. S lehce pokrčenými lokty přitáhni madla obloukem před sebe a pomalu je pusť zpět.", "Mírně pokročilý", "Stroj", "Hrudník", "Rozpažování na kladkách ve stoje", null, "https://www.strengthlog.com/standing-cable-chest-fly/" },
                    { 25, "Chodidla na lavici nebo bedně, dlaně na zemi. Tělo drž v jedné linii, spouštěj hrudník k zemi a vytlač se zpět.", "Mírně pokročilý", "Vlastní váha", "Hrudník", "Kliky s nohama na vyvýšené podložce", null, "https://www.strengthlog.com/decline-push-up/" },
                    { 26, "Dlaně na lavici nebo stole, tělo v jedné linii. Spouštěj hrudník k okraji podložky a vytlač se zpět. Lehčí varianta kliků.", "Začátečník", "Vlastní váha", "Hrudník", "Kliky o vyvýšenou podložku", null, "https://www.strengthlog.com/incline-push-up/" },
                    { 27, "Leh na lavici pod vedenou osou multipressu. Uvolni pojistky, spouštěj osu ke spodní části hrudníku a vytlač ji zpět.", "Začátečník", "Stroj", "Hrudník", "Bench press v multipressu", null, "https://www.strengthlog.com/smith-machine-bench-press/" },
                    { 28, "Jedno koleno a dlaň opřené o lavici, záda rovná. Jednoručku přitahuj k boku a pomalu ji spouštěj. Pak vystřídej strany.", "Začátečník", "Jednoručky", "Záda", "Přítahy jednoručky v předklonu", null, "https://www.strengthlog.com/dumbbell-row/" },
                    { 29, "Stoj rozkročmo nad osou, předklon s rovnými zády. Přitahuj konec osy s madlem k hrudníku a kontrolovaně ji spusť.", "Mírně pokročilý", "Velká činka", "Záda", "Přítahy T-osy", null, "https://www.strengthlog.com/t-bar-row/" },
                    { 30, "Předklon s trupem téměř rovnoběžně se zemí. Činku přitáhni ze země k břichu a v každém opakování ji polož zpět na zem.", "Pokročilý", "Velká činka", "Záda", "Pendlayovy přítahy", null, "https://www.strengthlog.com/pendlay-row/" },
                    { 31, "Vsedě, chodidla opřená, záda rovná. Přitahuj úzké madlo k břichu, lopatky stáhni k sobě a pomalu paže natáhni.", "Začátečník", "Stroj", "Záda", "Veslování na kladce vsedě", null, "https://www.strengthlog.com/cable-close-grip-seated-row/" },
                    { 32, "Vsedě s hrudníkem opřeným o opěrku. Přitahuj madla k tělu, stáhni lopatky a kontrolovaně je vrať.", "Začátečník", "Stroj", "Záda", "Veslování na stroji", null, "https://www.strengthlog.com/seated-machine-row/" },
                    { 33, "Vis na hrazdě podhmatem na šířku ramen. Přitáhni se bradou nad hrazdu a pomalu se spusť do visu.", "Mírně pokročilý", "Vlastní váha", "Záda", "Shyby podhmatem", null, "https://www.strengthlog.com/chin-up/" },
                    { 34, "Vis pod nízko položenou osou nebo hrazdou, tělo rovné, paty na zemi. Přitahuj hrudník k ose a spusť se zpět.", "Začátečník", "Vlastní váha", "Záda", "Přítahy ve visu ležmo", null, "https://www.strengthlog.com/inverted-row/" },
                    { 35, "Vsedě uchop úzké madlo kladky. Stahuj ho k horní části hrudníku, lokty veď podél těla a pomalu ho pusť zpět.", "Začátečník", "Stroj", "Záda", "Stahování kladky úzkým úchopem", null, "https://www.strengthlog.com/close-grip-lat-pulldown/" },
                    { 36, "Ve stoje před horní kladkou, paže téměř natažené. Stahuj tyč obloukem až ke stehnům a pomalu ji vrať nahoru.", "Mírně pokročilý", "Stroj", "Záda", "Stahování kladky nataženými pažemi", null, "https://www.strengthlog.com/straight-arm-lat-pulldown/" },
                    { 37, "Na hyperextenzní lavici, kyčle opřené o polštář. Předkloň se v kyčlích a zvedni trup zpět do roviny s nohama.", "Začátečník", "Vlastní váha", "Záda", "Hyperextenze", null, "https://www.strengthlog.com/back-extension/" },
                    { 38, "Ve stoje drž činku v natažených pažích před stehny. Zvedni ramena co nejvýš k uším a pomalu je spusť.", "Začátečník", "Velká činka", "Záda", "Krčení ramen s velkou činkou", null, "https://www.strengthlog.com/barbell-shrug/" },
                    { 39, "Ve stoje jednoručky podél těla. Zvedni ramena co nejvýš k uším, krátce vydrž a pomalu je spusť.", "Začátečník", "Jednoručky", "Záda", "Krčení ramen s jednoručkami", null, "https://www.strengthlog.com/dumbbell-shrug/" },
                    { 40, "Široký postoj, špičky vytočené ven, úchop mezi koleny. S rovnými zády zvedni činku do stoje a stejnou cestou ji polož.", "Pokročilý", "Velká činka", "Záda", "Sumo mrtvý tah", null, "https://www.strengthlog.com/sumo-deadlift/" },
                    { 41, "Jednoručky na zemi vedle chodidel. S rovnými zády je zvedni do stoje prací nohou a kyčlí a kontrolovaně je polož.", "Začátečník", "Jednoručky", "Záda", "Mrtvý tah s jednoručkami", null, "https://www.strengthlog.com/dumbbell-deadlift/" },
                    { 42, "Činka na horní části zad, kolena lehce pokrčená. S rovnými zády se předkloň v kyčlích a vrať se do stoje.", "Pokročilý", "Velká činka", "Záda", "Good morning", null, "https://www.strengthlog.com/good-morning/" },
                    { 43, "Leh na břiše, paže natažené před hlavou. Zvedni současně paže, hrudník a nohy od země, krátce vydrž a pomalu se polož.", "Začátečník", "Vlastní váha", "Záda", "Superman", null, "https://www.strengthlog.com/superman-raise/" },
                    { 44, "Leh na břiše na šikmé lavici, jednoručky visí dolů. Přitahuj je k bokům, stáhni lopatky a pomalu paže natáhni.", "Začátečník", "Jednoručky", "Záda", "Přítahy jednoruček s oporou hrudníku", null, "https://www.strengthlog.com/chest-supported-dumbbell-row/" },
                    { 45, "Činka vpředu na ramenou, lokty vysoko. Jdi dolů do dřepu se vzpřímeným trupem a vytlač se zpět nahoru.", "Pokročilý", "Velká činka", "Nohy", "Přední dřep", null, "https://www.strengthlog.com/front-squat/" },
                    { 46, "Jednoručku drž oběma rukama svisle u hrudníku. Jdi dolů do hlubokého dřepu se vzpřímeným trupem a vytlač se nahoru.", "Začátečník", "Jednoručky", "Nohy", "Goblet dřep", null, "https://www.strengthlog.com/goblet-squat/" },
                    { 47, "Zadní noha opřená nártem o lavici, přední v kroku před tělem. Pokrč přední koleno a spusť se dolů, pak se vytlač zpět. Vystřídej nohy.", "Mírně pokročilý", "Jednoručky", "Nohy", "Bulharský dřep", null, "https://www.strengthlog.com/bulgarian-split-squat/" },
                    { 48, "Vsedě v leg pressu, chodidla na plošině na šířku ramen. Pokrč kolena k hrudníku a vytlač plošinu zpět, kolena úplně nepropínej.", "Začátečník", "Stroj", "Nohy", "Leg press", null, "https://www.strengthlog.com/leg-press/" },
                    { 49, "Záda opřená o opěrku stroje, ramena pod polštáři. Jdi dolů do dřepu a vytlač se zpět nahoru.", "Mírně pokročilý", "Stroj", "Nohy", "Hack dřep na stroji", null, "https://www.strengthlog.com/hack-squat-machine/" },
                    { 50, "Vsedě na stroji, holeně za válcem. Propni kolena a zvedni válec nahoru, pak ho pomalu spusť.", "Začátečník", "Stroj", "Nohy", "Předkopávání na stroji", null, "https://www.strengthlog.com/leg-extension/" },
                    { 51, "Leh na břiše na stroji, válec nad patami. Pokrč kolena a přitáhni válec k hýždím, pak ho pomalu spusť.", "Začátečník", "Stroj", "Nohy", "Zakopávání vleže na stroji", null, "https://www.strengthlog.com/lying-leg-curl/" },
                    { 52, "Vsedě na stroji, válec pod lýtky a stehna zajištěná. Pokrč kolena a stáhni válec pod sedák, pak ho pomalu pusť zpět.", "Začátečník", "Stroj", "Nohy", "Zakopávání vsedě na stroji", null, "https://www.strengthlog.com/seated-leg-curl/" },
                    { 53, "Činka na horní části zad. Udělej dlouhý krok vpřed, pokrč obě kolena a vrať se zpět do stoje. Vystřídej nohy.", "Mírně pokročilý", "Velká činka", "Nohy", "Výpady s velkou činkou", null, "https://www.strengthlog.com/barbell-lunge/" },
                    { 54, "Jednoručky podél těla. Udělej dlouhý krok vzad, pokrč obě kolena a vrať se do stoje. Vystřídej nohy.", "Začátečník", "Jednoručky", "Nohy", "Výpady vzad", null, "https://www.strengthlog.com/reverse-dumbbell-lunge/" },
                    { 55, "Jednoručky podél těla. Postupuj vpřed střídavými výpady, zadní koleno vždy směřuje k zemi.", "Mírně pokročilý", "Jednoručky", "Nohy", "Chůze ve výpadech", null, "https://www.strengthlog.com/dumbbell-walking-lunge/" },
                    { 56, "Chodidla na šířku ramen, paže před tělem. Jdi dolů do dřepu s rovnými zády a vytlač se zpět nahoru.", "Začátečník", "Vlastní váha", "Nohy", "Dřep s vlastní vahou", null, "https://www.strengthlog.com/air-squat/" },
                    { 57, "Celé chodidlo na lavici nebo bedně. Vystup nahoru silou přední nohy a pomalu sestup. Pro větší zátěž drž v rukou jednoručky. Vystřídej nohy.", "Začátečník", "Vlastní váha", "Nohy", "Výstupy na lavici", null, "https://www.strengthlog.com/step-up/" },
                    { 58, "Jednoručky před stehny, kolena lehce pokrčená. S rovnými zády se předkloň v kyčlích a vrať se do stoje.", "Začátečník", "Jednoručky", "Nohy", "Rumunský mrtvý tah s jednoručkami", null, "https://www.strengthlog.com/dumbbell-romanian-deadlift/" },
                    { 59, "Horní část zad opřená o lavici, činka přes kyčle. Zvedni pánev až do roviny s trupem, stáhni hýždě a pomalu ji spusť.", "Mírně pokročilý", "Velká činka", "Nohy", "Hip thrust", null, "https://www.strengthlog.com/hip-thrust/" },
                    { 60, "Leh na zádech, kolena pokrčená, chodidla na zemi. Zvedni pánev, až tělo tvoří od ramen ke kolenům rovnou linii, a pomalu ji spusť.", "Začátečník", "Vlastní váha", "Nohy", "Hýžďový most", null, "https://www.strengthlog.com/glute-bridge/" },
                    { 61, "Špičky na hraně stupínku, ramena pod polštáři stroje. Zvedni se na špičky co nejvýš a pomalu spusť paty pod úroveň stupínku.", "Začátečník", "Stroj", "Nohy", "Výpony ve stoje na stroji", null, "https://www.strengthlog.com/standing-calf-raise/" },
                    { 62, "Vsedě, kolena pod polštářem a špičky na stupínku. Zvedni paty co nejvýš a pomalu je spusť dolů.", "Začátečník", "Stroj", "Nohy", "Výpony vsedě na stroji", null, "https://www.strengthlog.com/seated-calf-raise/" },
                    { 63, "Vsedě na stroji, polštáře z vnější strany kolen. Roztlač kolena od sebe a pomalu je vrať zpět.", "Začátečník", "Stroj", "Nohy", "Unožování na stroji", null, "https://www.strengthlog.com/hip-abduction-machine/" },
                    { 64, "Vsedě na stroji, polštáře z vnitřní strany kolen. Stlač kolena k sobě a pomalu je vrať zpět.", "Začátečník", "Stroj", "Nohy", "Přinožování na stroji", null, "https://www.strengthlog.com/hip-adduction-machine/" },
                    { 65, "Klek, paty zajištěné. S rovným tělem se co nejpomaleji spouštěj vpřed k zemi, zachyť se dlaněmi a vrať se zpět.", "Pokročilý", "Vlastní váha", "Nohy", "Nordické zakopávání", null, "https://www.strengthlog.com/nordic-hamstring-eccentric/" },
                    { 66, "Stoj na jedné noze, druhá natažená před tělem. Jdi dolů do hlubokého dřepu na stojné noze a vytlač se zpět.", "Pokročilý", "Vlastní váha", "Nohy", "Dřep na jedné noze", null, "https://www.strengthlog.com/pistol-squat/" },
                    { 67, "Jdi dolů do dřepu a z něj se odraz co nejvýš do výskoku. Doskoč měkce na špičky a plynule pokračuj dalším opakováním.", "Mírně pokročilý", "Vlastní váha", "Nohy", "Výskoky z dřepu", null, "https://www.strengthlog.com/jump-squat/" },
                    { 68, "Vsedě na lavici s opěrkou, jednoručky ve výšce ramen. Vytlač je nad hlavu a pomalu je vrať k ramenům.", "Začátečník", "Jednoručky", "Ramena", "Tlaky s jednoručkami vsedě", null, "https://www.strengthlog.com/seated-dumbbell-shoulder-press/" },
                    { 69, "Jednoručky před obličejem, dlaně k sobě. Při tlaku nad hlavu otáčej dlaně dopředu a při spouštění je otoč zpět.", "Mírně pokročilý", "Jednoručky", "Ramena", "Arnoldovy tlaky", null, "https://www.strengthlog.com/arnold-press/" },
                    { 70, "Ve stoje, jednoručky před stehny. Zvedej je natažené vpřed do výšky ramen a pomalu je spouštěj.", "Začátečník", "Jednoručky", "Ramena", "Předpažování s jednoručkami", null, "https://www.strengthlog.com/dumbbell-front-raise/" },
                    { 71, "Bokem ke spodní kladce, madlo ve vzdálenější ruce. Zvedni paži do strany do výšky ramen a pomalu ji spusť. Vystřídej strany.", "Mírně pokročilý", "Stroj", "Ramena", "Upažování na kladce", null, "https://www.strengthlog.com/cable-lateral-raise/" },
                    { 72, "Předklon s rovnými zády, jednoručky pod hrudníkem. S lehce pokrčenými lokty rozpaž do stran a pomalu paže vrať.", "Začátečník", "Jednoručky", "Ramena", "Rozpažování v předklonu", null, "https://www.strengthlog.com/reverse-dumbbell-flyes/" },
                    { 73, "Lano na kladce ve výšce obličeje. Přitahuj ho k obličeji, lokty veď vysoko do stran a konce lana roztáhni od sebe.", "Začátečník", "Stroj", "Ramena", "Face pull", null, "https://www.strengthlog.com/face-pull/" },
                    { 74, "Vsedě, záda opřená, madla ve výšce ramen. Vytlač madla nad hlavu a kontrolovaně je vrať.", "Začátečník", "Stroj", "Ramena", "Tlaky na ramenním stroji", null, "https://www.strengthlog.com/machine-shoulder-press/" },
                    { 75, "Vsedě čelem k opěrce stroje, paže natažené před tělem. Rozpaž madla dozadu do stran a pomalu je vrať.", "Začátečník", "Stroj", "Ramena", "Zpětné rozpažování na stroji", null, "https://www.strengthlog.com/reverse-machine-fly/" },
                    { 76, "Činka na ramenou. Krátce podřepni a švihem nohou pomoz vytlačit činku nad hlavu do propnutých paží, pak ji spusť na ramena.", "Pokročilý", "Velká činka", "Ramena", "Push press", null, "https://www.strengthlog.com/push-press/" },
                    { 77, "Ve stoje, činka v natažených pažích před stehny. Přitahuj ji podél těla k hrudníku, lokty veď do stran a výš než zápěstí.", "Mírně pokročilý", "Velká činka", "Ramena", "Přítahy velké činky k bradě", null, "https://www.strengthlog.com/barbell-upright-row/" },
                    { 78, "Stojka na rukou, nohy opřené o zeď. Pokrčením loktů spusť hlavu k zemi a vytlač se zpět do propnutých paží.", "Pokročilý", "Vlastní váha", "Ramena", "Kliky ve stojce", null, "https://www.strengthlog.com/handstand-push-up/" },
                    { 79, "Ve stoje, činka podhmatem na šířku ramen, lokty u těla. Zvedni činku k ramenům a pomalu ji spusť.", "Začátečník", "Velká činka", "Biceps", "Bicepsový zdvih s velkou činkou", null, "https://www.strengthlog.com/barbell-curl/" },
                    { 80, "Ve stoje, dlaně otočené k tělu. Zvedej jednoručky k ramenům bez otáčení zápěstí a pomalu je spusť.", "Začátečník", "Jednoručky", "Biceps", "Kladivové zdvihy", null, "https://www.strengthlog.com/hammer-curl/" },
                    { 81, "Vsedě, loket opřený o vnitřní stranu stehna. Zvedni jednoručku k rameni a pomalu ji spusť. Vystřídej ruce.", "Začátečník", "Jednoručky", "Biceps", "Koncentrovaný zdvih", null, "https://www.strengthlog.com/concentration-curl/" },
                    { 82, "Paže opřené o šikmou opěrku Scottovy lavice. Zvedni činku k ramenům a pomalu ji spusť téměř do natažení.", "Mírně pokročilý", "Velká činka", "Biceps", "Bicepsový zdvih na Scottově lavici", null, "https://www.strengthlog.com/barbell-preacher-curl/" },
                    { 83, "Vsedě na lavici skloněné dozadu, paže visí za tělem. Zvedej jednoručky k ramenům a pomalu je spusť.", "Mírně pokročilý", "Jednoručky", "Biceps", "Bicepsový zdvih na šikmé lavici", null, "https://www.strengthlog.com/incline-dumbbell-curl/" },
                    { 84, "Ve stoje před spodní kladkou s rovnou tyčí. Lokty u těla, zvedni tyč k ramenům a pomalu ji spusť.", "Začátečník", "Stroj", "Biceps", "Bicepsový zdvih na kladce", null, "https://www.strengthlog.com/cable-curl-with-bar/" },
                    { 85, "Ve stoje drž EZ činku za zalomená místa, lokty u těla. Zvedni ji k ramenům a pomalu ji spusť.", "Začátečník", "Velká činka", "Biceps", "Bicepsový zdvih s EZ činkou", null, "https://www.strengthlog.com/ez-curl/" },
                    { 86, "Ve stoje drž činku nadhmatem, lokty u těla. Zvedni ji k ramenům a pomalu ji spusť. Zapojuje i předloktí.", "Mírně pokročilý", "Velká činka", "Biceps", "Bicepsový zdvih nadhmatem", null, "https://www.strengthlog.com/reverse-barbell-curl/" },
                    { 87, "Ve stoje před horní kladkou, lokty u těla. Stahuj tyč dolů až do propnutí loktů a pomalu ji pusť zpět.", "Začátečník", "Stroj", "Triceps", "Stahování kladky na triceps s tyčí", null, "https://www.strengthlog.com/tricep-pushdown-with-bar/" },
                    { 88, "Ve stoje před horní kladkou s lanem, lokty u těla. Stahuj lano dolů, na konci roztáhni jeho konce od sebe a pomalu ho pusť zpět.", "Začátečník", "Stroj", "Triceps", "Stahování kladky na triceps s lanem", null, "https://www.strengthlog.com/tricep-pushdown-with-rope/" },
                    { 89, "Leh na lavici, úchop o něco užší než ramena. Činku spouštěj k hrudníku s lokty u těla a vytlač ji zpět.", "Mírně pokročilý", "Velká činka", "Triceps", "Bench press úzkým úchopem", null, "https://www.strengthlog.com/close-grip-bench-press/" },
                    { 90, "Ve stoje drž jednoručku oběma rukama nad hlavou. Pokrčením loktů ji spusť za hlavu a propnutím vrať nahoru.", "Začátečník", "Jednoručky", "Triceps", "Tricepsové extenze s jednoručkou nad hlavou", null, "https://www.strengthlog.com/dumbbell-standing-triceps-extension/" },
                    { 91, "Zády ke kladce, lano za hlavou, lokty míří vpřed. Propni lokty a vytlač lano nad hlavu, pak ho pomalu vrať.", "Mírně pokročilý", "Stroj", "Triceps", "Tricepsové extenze na kladce nad hlavou", null, "https://www.strengthlog.com/overhead-cable-triceps-extension/" },
                    { 92, "Dlaně na okraji lavice za tělem, nohy natažené před sebou. Pokrč lokty, spusť se dolů a vytlač se zpět.", "Začátečník", "Vlastní váha", "Triceps", "Kliky na lavici zády", null, "https://www.strengthlog.com/bench-dip/" },
                    { 93, "Dlaně pod rameny nebo blíž u sebe, lokty u těla. Spouštěj hrudník k zemi a vytlač se zpět.", "Mírně pokročilý", "Vlastní váha", "Triceps", "Kliky s úzkým postavením rukou", null, "https://www.strengthlog.com/close-grip-push-up/" },
                    { 94, "Leh na lavici, jednoručky nad hrudníkem. Pokrčením loktů je spusť vedle hlavy a propnutím vrať nahoru, lokty drž na místě.", "Mírně pokročilý", "Jednoručky", "Triceps", "Tricepsové extenze s jednoručkami vleže", null, "https://www.strengthlog.com/dumbbell-lying-triceps-extension/" },
                    { 95, "Opora na předloktích a špičkách, tělo v jedné linii od hlavy po paty. Zpevni břicho a hýždě a vydrž.", "Začátečník", "Vlastní váha", "Břicho", "Prkno", null, "https://www.strengthlog.com/plank/" },
                    { 96, "Opora na jednom předloktí a boku chodidla, tělo v jedné linii. Drž pánev nahoře a vydrž. Vystřídej strany.", "Začátečník", "Vlastní váha", "Břicho", "Boční prkno", null, "https://www.strengthlog.com/side-plank/" },
                    { 97, "Vis na hrazdě. Zvedni natažené nohy alespoň do vodorovné polohy bez houpání a pomalu je spusť.", "Pokročilý", "Vlastní váha", "Břicho", "Zvedání nohou ve visu", null, "https://www.strengthlog.com/hanging-leg-raise/" },
                    { 98, "Vis na hrazdě. Přitáhni pokrčená kolena k hrudníku a pomalu je spusť bez houpání.", "Mírně pokročilý", "Vlastní váha", "Břicho", "Přitahování kolen ve visu", null, "https://www.strengthlog.com/hanging-knee-raise/" },
                    { 99, "Leh na zádech, nohy natažené, bedra přitisknutá k zemi. Zvedni nohy do svislé polohy a pomalu je spusť těsně nad zem.", "Začátečník", "Vlastní váha", "Břicho", "Zvedání nohou vleže", null, "https://www.strengthlog.com/lying-leg-raise/" },
                    { 100, "Leh na zádech, kolena pokrčená, chodidla na zemi. Zvedni trup až do sedu a pomalu se vrať do lehu.", "Začátečník", "Vlastní váha", "Břicho", "Sedy-lehy", null, "https://www.strengthlog.com/sit-up/" },
                    { 101, "Leh na zádech, ruce u hlavy. Střídavě přitahuj loket k opačnému kolenu, druhou nohu přitom natahuj.", "Začátečník", "Vlastní váha", "Břicho", "Bicyklové zkracovačky", null, "https://www.strengthlog.com/bicycle-crunch/" },
                    { 102, "Klek před horní kladkou, lano u hlavy. Stažením břicha se skrč k zemi a pomalu se vrať, pánev drž na místě.", "Mírně pokročilý", "Stroj", "Břicho", "Zkracovačky na kladce", null, "https://www.strengthlog.com/cable-crunch/" },
                    { 103, "Leh na zádech, paže nahoru a kolena pokrčená nad kyčlemi. Střídavě natahuj opačnou ruku a nohu, bedra drž na zemi.", "Začátečník", "Vlastní váha", "Břicho", "Dead bug", null, "https://www.strengthlog.com/dead-bugs/" },
                    { 104, "Opora na dlaních jako při klicích. Střídavě rychle přitahuj kolena k hrudníku, pánev drž nízko.", "Začátečník", "Vlastní váha", "Břicho", "Horolezec", null, "https://www.strengthlog.com/mountain-climbers/" },
                    { 105, "Ve stoje, jednoručka v jedné ruce. Ukloň se k ní do strany a vrať se do stoje silou šikmých svalů. Vystřídej strany.", "Začátečník", "Jednoručky", "Břicho", "Úklony s jednoručkou", null, "https://www.strengthlog.com/dumbbell-side-bend/" },
                    { 106, "Bokem k horní kladce, madlo v obou rukou. Táhni ho šikmo dolů přes tělo k opačnému koleni s rotací trupu a pomalu ho vrať.", "Mírně pokročilý", "Stroj", "Břicho", "Dřevorubec na kladce", null, "https://www.strengthlog.com/cable-machine-wood-chop-high-to-low/" },
                    { 107, "Leh na zádech, bedra přitisknutá k zemi. Zvedni natažené paže, ramena a nohy těsně nad zem a vydrž.", "Mírně pokročilý", "Vlastní váha", "Břicho", "Hollow hold", null, "https://www.strengthlog.com/hollow-hold/" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 1,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 2,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 3,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 4,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 5,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 6,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 7,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 8,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 9,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 10,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 11,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 12,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 13,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 14,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 15,
                column: "Source",
                value: null);

            migrationBuilder.UpdateData(
                table: "Exercises",
                keyColumn: "Id",
                keyValue: 16,
                column: "Source",
                value: null);
        }
    }
}
