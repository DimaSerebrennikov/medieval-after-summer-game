using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LocalizationScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI restart;
    [SerializeField] TextMeshProUGUI goOn;
    [SerializeField] TextMeshProUGUI goOut;
    [SerializeField] TextMeshProUGUI other;
    [SerializeField] TextMeshProUGUI characters;
    [SerializeField] TextMeshProUGUI language;
    [SerializeField] TextMeshProUGUI returnText;
    [SerializeField] TextMeshProUGUI blockAd;
    [SerializeField] TextMeshProUGUI aboutGame;
    [SerializeField] TextMeshProUGUI aboutGameText;
    [SerializeField] TextMeshProUGUI aboutMe;
    [SerializeField] TextMeshProUGUI aboutMeText;
    [SerializeField] TextMeshProUGUI hero2;
    [SerializeField] TextMeshProUGUI hero3;
    [SerializeField] TextMeshProUGUI sound;
    [SerializeField] TextMeshProUGUI descriptionHpHero;
    [SerializeField] TextMeshProUGUI descriptionHpEnemy;
    [SerializeField] TextMeshProUGUI descriptionHpLvl;
    [SerializeField] TextMeshProUGUI descriptionAgLvl;
    [SerializeField] TextMeshProUGUI descriptionDmgLvl;

    public void TranslateRussian(bool a)
    {
        ChangeFontForLanguage("Noto");
        if (a) { TypeSoundScript.PlayTypeSound(); }
        PlayerPrefs.SetInt("Language",0);
        returnText.fontSize = 50f;
        goOn.fontSize = 50f;
        restart.SetText("Перепройти");  
        goOn.SetText("Продолжить");
        goOut.SetText("Уйти");
        other.SetText("Другое");
        characters.SetText("Персонажи");
        language.SetText("Язык");
        returnText.SetText("Вернуться");
        blockAd.SetText("<3");
        MenuOtherScript.soundOff = "Звук: Выкл";
        MenuOtherScript.soundOn = "Звук: Вкл";
        if (AudioListener.volume == 1)
        {
            sound.SetText(MenuOtherScript.soundOn);
        }
        else
        {
            sound.SetText(MenuOtherScript.soundOff);
        }
        aboutGame.SetText("Об игре");
        aboutGameText.SetText("Как играть\n" +
"В начале игры герой имеет 3 случайных предмета со своими значениями и свойствами, первый - здоровье, второй - ловкость, третий - урон, нажав на каждый можно узнать его свойства. Правее видны предметы противника. Если считаете, что противника не победить, нажимайте кнопку прыжка, которая пропустит противника. Спустя некоторое время бега, герой столкнётся с противником, и тогда начнёться автоматический бой, во время которого можно скидывать на противника дополнительный урон. После победы, вы можете выбрать один из предметов противника или улучшить свои\n\n" +
"Особенности предметов\n" +
"В начале боя в первую очередь срабатывают предметы улучшения и уменьшения показателей, далее остальные(они не конфликтуют) и в конце приравнивание здоровья.\n" +
"При отражении, эффект считается от лица того, кто отражает, какашка не отражается, при отражении ловкость не изменяеться \n\n" +
"Ловкость\n" +
"Перед столкновением берётся значение мнимой ловкости, которая равна значению ловкости + сумма ловкостей при промахах. У кого мнимая ловкость больше - тот и бьёт.\n\n" +
"Баланс\n" +
"Идеальный.(баланс игры взял половину времени создания игры)\n\n" +
"При нажатии что-то летит\n" +
"Это что-то наносит урон от 4% макс хп\n\n" +
"Вторая часть?\n" +
"Будет\n\n" +
"Сюжет\n" +
"Как по мне лучше не делать, чем делать плохо. В следующей части будет!\n\n" +
"Если нашли баг или грамматическую ошибку, пожалуйста напишите мне, я буду очень благодарен: seredimm@gmail.com\n");
        aboutMe.SetText("Обо мне");
        aboutMeText.SetText("Я украинец, который до войны 8 лет рисовал иллюстрации и планировал создавать игры, благодаря всей той поддержке что исходит от вас Украине, я могу продолжить заниматься своим делом, спасибо.\n\n Это моя первая игра, где я впервые нарисовал анимацию и впервые сделал код под идею геймплея, которую придумал 4 года назад.\n\n");
        hero2.SetText("При нажатии, взывает к могущественной силе пернатых");
        hero3.SetText("Каждый удар увеличивает весь наносимый урон на 0.5%, до гибели");

        DescriptionItems.hpShieldHp = "Увеличивает недостающее здоровье\n(от 200% ловкости противника)";
        DescriptionItems.agShieldHp = "После каждого попадания восстанавливает количество здоровья до 85% ловкости";
        DescriptionItems.dmgShieldHp = "Приравнивает максимальное здоровье героя и противника к среднему и обновляет здоровье героя";
        DescriptionItems.hpShieldAg = "+42% здоровья,\n-30% ловкости";
        DescriptionItems.agShieldAg = "Бросаете нож, который отравляет\n(от % ловкости противника)";
        DescriptionItems.dmgShieldAg = "Первый успешный удар наносит 250% урона,\nпосле чего уменьшает урон героя до 50%";
        DescriptionItems.hpShieldDmg = "+42% здоровья,\n-30% урона";
        DescriptionItems.agShieldDmg = "Уменьшает % всего полученого урона\n(от % разницы урона и ловкости)";
        DescriptionItems.dmgShieldDmg = "Первый полученный урон с эффектами перенаправляется в противника.\nУменьшает урон на 20%";

        DescriptionItems.hpHorseHp = "При каждом ударе вытягивает максимальное здоровье противника" +
           "\n(от 15% недостающего здоровья)\nи востанавливает 70% от полученого\n(-70% урона)";
        DescriptionItems.agHorseHp = "+42% ловкость,\n-30% здоровья";
        DescriptionItems.dmgHorseHp = "Каждый удар увеличивает здоровье\n(от 23% урона)";
        DescriptionItems.hpHorseAg = "Противник вместо востановления здоровья получает половину урона от положеного исцеления";
        DescriptionItems.agHorseAg = "Замедляет лошадей";
        DescriptionItems.dmgHorseAg = "При каждом промахе увеличивает урон героя на 24%,\nпри попадании сбрасывает бонус";
        DescriptionItems.hpHorseDmg = "Каждый удар наносит себе\n(от 14% урона)\nи противнику\n(от 7% максимального здоровья героя)";
        DescriptionItems.agHorseDmg = "+42% ловкость,\n-30% урона";
        DescriptionItems.dmgHorseDmg = "При каждой стычке наносит урон\n(от 12%  урона противника)";

        DescriptionItems.hpSpearHp = "Увеличивает ловкость\n(от 6% недостающего здоровья)";
        DescriptionItems.agSpearHp = "При здоровье меньше ловкости увеличивает ловкость\n(от 35% ловкости)";
        DescriptionItems.dmgSpearHp = "+42% урона,\n-30% здоровье";
        DescriptionItems.hpSpearAg = "После первого промаха исцеляет противника и героя\n(от 30% разницы максимального здоровья и ловкости героя";
        DescriptionItems.agSpearAg = "Регенерация здоровья\n(от % урона противника),\nесли здоровье максимальное, увеличивает его значение в 1.5 раза быстрее";
        DescriptionItems.dmgSpearAg = "+42% урона,\n-30% ловкости";
        DescriptionItems.hpSpearDmg = "Даёт броню, которая уменьшает урон в единицах\n(от 7% текущего здоровья)";
        DescriptionItems.agSpearDmg = "На 32-й секунде прираванивает здоровье противника к урону героя + 1, если здоровье выше урона";
        DescriptionItems.dmgSpearDmg = "Каждая вторая стычка пропускается";
        DescriptionItems.HideButtonDes();
    }
    public void TranslateEnglish(bool a)
    {
        PlayerPrefs.SetInt("Language", 1);
        ChangeFontForLanguage("Noto");
        if (a) { TypeSoundScript.PlayTypeSound(); }   
        returnText.fontSize = 70f;
        goOn.fontSize = 70f;
        restart.SetText("Restart");
        goOn.SetText("Go on");
        goOut.SetText("Go out");
        other.SetText("Other");
        characters.SetText("Characters");
        language.SetText("Language");
        returnText.SetText("Return");
        blockAd.SetText("<3");
        MenuOtherScript.soundOff = "Sound: Off";
        MenuOtherScript.soundOn = "Sound: On";
        if (AudioListener.volume == 1)
        {
            sound.SetText(MenuOtherScript.soundOn);
        }
        else
        {
            sound.SetText(MenuOtherScript.soundOff);
        }
        aboutGame.SetText("About game");
        aboutGameText.SetText("How to play\n" +
"At the beginning of the game, the hero has 3 random items with their own values and properties, the first is health, the second is agility, the third is damage, by clicking on each one you can find out its properties. Enemy objects are visible to the right. If you think that the enemy cannot be defeated, press the jump button, which will skip the enemy. After some time of running, the hero will collide with the enemy, and then an automatic battle will begin, during which you can drop additional damage on the enemy. After the victory, you can choose one of the opponent's items or improve your own\n\n" +
"Item features\n" +
"At the beginning of the battle, first of all, items of improvement and reduction of indicators work, then the rest (they do not conflict), and at the end, equalization of health.\n" +
"When reflected, the effect is calculated from the face of the one who reflects, the poop is not reflected. When reflected, agility does not change\n\n" +
"Agility\n" +
"Before the collision, the value of imaginary dexterity is taken, which is equal to the agility value + the sum of agility on misses. Whoever has more imaginary dexterity - one beats.\n\n" +
"Balance\n" +
"Perfect.(Game balance took half the time of making the game)\n\n" +
"When pressed, something flies\n" +
"This something deals damage from 4% of max health\n\n" +
"The second part?\n" +
"Will be\n\n" +
"Plot\n" +
"I think it's better not to do it than to do it poorly. Will be in the next part!\n\n" +
"If you find a bug or grammatical mistake, please write to me, I will be very grateful: seredimm@gmail.com\n");
        aboutMe.SetText("About me");
        aboutMeText.SetText("I'm a Ukrainian who had been drawing illustrations for 8 years before the war and planned to create games, thanks to all the support, comes from you to Ukraine, I can continue to do my job, thank you.\n\n This is my first game where I first drew animation and for the first time I made a code for the idea of the gameplay, which I came up with 4 years ago.\n\n");
        hero2.SetText("When pressed, calls out to the mighty power of a feathered");
        hero3.SetText("Each hit increases all dealing damage by 0.5%, until death");

        DescriptionItems.hpShieldHp = "Increases missing health (by 200% enemy's agility)";
        DescriptionItems.agShieldHp = "After each hit, restores health up to 85% agility";
        DescriptionItems.dmgShieldHp = "Equals maximum hero and enemy's health to the average and refreshes hero's health";
        DescriptionItems.hpShieldAg = "+42% health, -30% agility";
        DescriptionItems.agShieldAg = "Throw a knife that poisons (by % enemy's agility)";
        DescriptionItems.dmgShieldAg = "The first successful hit deals 250% damage, after which it reduces hero's damage to 50%";
        DescriptionItems.hpShieldDmg = "+42% health, -30% damage";
        DescriptionItems.agShieldDmg = "Reduces % of all taken damage (by the % difference between damage and agility)";
        DescriptionItems.dmgShieldDmg = "The first received damage with effects is redirected to the enemy. Reduces damage by 20%";

        DescriptionItems.hpHorseHp = "With each hit, drains the enemy's maximum health (by 15% of missing health) and restores 70% of the received (-70% damage)";
        DescriptionItems.agHorseHp = "+42% agility, -30% health";
        DescriptionItems.dmgHorseHp = "Each hit increases health (by 23% damage)";
        DescriptionItems.hpHorseAg = "Opponent instead of restoring health takes half damage of intended healing";
        DescriptionItems.agHorseAg = "Slows down horses";
        DescriptionItems.dmgHorseAg = "Each miss increases the hero's damage by 24%, resets the bonus on hit";
        DescriptionItems.hpHorseDmg = "Each hit inflicts self-damage (by 14% damage) and the enemy (by 7% of hero's maximum health)";
        DescriptionItems.agHorseDmg = "+42% agility, -30% damage";
        DescriptionItems.dmgHorseDmg = "Deals damage with each collision (by 12% of enemy damage)";

        DescriptionItems.hpSpearHp = "Increases agility (by 6% of missing health)";
        DescriptionItems.agSpearHp = "When health less agility increases amount of agility (by 35% agility)";
        DescriptionItems.dmgSpearHp = "+42% damage, -30% health";
        DescriptionItems.hpSpearAg = "After the first miss, heals enemy and hero (by 30% of the difference between hero’s maximum health and agility)";
        DescriptionItems.agSpearAg = "Health regeneration (by % of enemy damage), if health is at maximum, increases its value 1.5 times faster";
        DescriptionItems.dmgSpearAg = "+42% damage, -30% agility";
        DescriptionItems.hpSpearDmg = "Grants armor that reduces damage in units (by 7% of current health)";
        DescriptionItems.agSpearDmg = "At the 32nd second, enemy's health is equal to hero's damage + 1 if health is higher than damage";
        DescriptionItems.dmgSpearDmg = "Each second collision is skipped";
        DescriptionItems.HideButtonDes();
    }
    public void TranslateUkrainian(bool a)
    {
        PlayerPrefs.SetInt("Language", 2);
        if (a) { TypeSoundScript.PlayTypeSound(); }
        ChangeFontForLanguage("Noto");
        returnText.fontSize = 50f;
        goOn.fontSize = 50f;
        restart.SetText("Перепройти");
        goOn.SetText("Продовжити");
        goOut.SetText("Вийти");
        other.SetText("Інше");
        characters.SetText("Персонажі");
        language.SetText("Мова");
        returnText.SetText("Повернутися");
        blockAd.SetText("<3");
        MenuOtherScript.soundOff = "Звук: Вимкнутий";
        MenuOtherScript.soundOn = "Звук: Увімкнутий";
        if (AudioListener.volume == 1)
        {
            sound.SetText(MenuOtherScript.soundOn);
        }
        else
        {
            sound.SetText(MenuOtherScript.soundOff);
        }
        aboutGame.SetText("Про гру");
        aboutGameText.SetText("Як грати\n" +
"На початку гри герой має 3 випадкові предмети зі своїми значеннями та властивостями, перший - здоров'я, другий - спритність, третій - втрата, натиснувши на кожен можна дізнатися його властивості. Правіше видно предмети противника. Якщо вважаєте, що противника не перемогти, натискайте кнопку Через деякий час бігу, герой зіткнеться з противником, і тоді почнеться автоматичний бій, під час якого можна скидати на супротивника додаткову шкоду." +
"Особливості предметів\n" +
"На початку бою в першу чергу спрацьовують предмети покращення та зменшення показників, далі решта (вони не конфліктують) і в кінці прирівнювання здоров'я.\n" +
"При відбитті ефект розраховується від обличчя того, хто відбиває, кал не відбивається. При відображенні спритність не змінюється \n\n" +
"Спритність\n" +
"Перед зіткненням береться значення уявної спритності, яка дорівнює значенню спритності + сума спритностей при промахах. У кого уявна спритність більше - той і б'є.\n\n" +
"Баланс\n" +
"Ідеальний.(баланс гри взяв половину часу створення гри)\n\n" +
"При натисканні щось летить\n" +
"Це щось завдає шкоди від 4% макс хп\n" +
"Друга частина?\n" +
"Буде\n\n" +
"Сюжет\n" +
"Як на мене краще не робити, ніж робити погано. У наступній частині буде! \n\n" +
"Якщо знайшли баг або граматичну помилку, будь ласка, напишіть мені, я буду дуже вдячний: seredimm@gmail.com");
        aboutMe.SetText("Про мене");
        aboutMeText.SetText("Я українець, який 8 років до війни малював ілюстрації і планував створювати ігри, завдяки всій вашій підтримці в Україні, я можу продовжувати працювати, дякую.\n\n Це моя перша гра, де я вперше намалював анімацію і вперше зробив код для ідеї геймплею, яку придумав 4 роки тому.\n\n");
        hero2.SetText("При натисканні, закликає до могутньої сили пернатих");
        hero3.SetText("Кожен удар збільшує всю наносиму шкоду на 0.5%, до загибелі");

        DescriptionItems.hpShieldHp = "Збільшує недостатнє здоров'я (від 200% спритності супротивника)";
        DescriptionItems.agShieldHp = "Після кожного влучення відновлює кількість здоров'я до 85% спритності";
        DescriptionItems.dmgShieldHp = "Прирівнює максимальне здоров'я героя та супротивника до середнього та оновлює здоров'я героя";
        DescriptionItems.hpShieldAg = "+42% здоров'я,\n-30% спритності";
        DescriptionItems.agShieldAg = "Кидаєте ніж, який отруює (від % спритності супротивника)";
        DescriptionItems.dmgShieldAg = "Перший успішний удар наносить 250% шкоди,\nпісля чого зменшує шкоду героя до 50%";
        DescriptionItems.hpShieldDmg = "+42% здоров'я,\n-30% шкоди";
        DescriptionItems.agShieldDmg = "Зменшує % всієї отримної шкоди\n(від % різниці шкоди та спритності)";
        DescriptionItems.dmgShieldDmg = "Перша отримана шкода з ефектами перенаправляється в противника.\nЗменшує шкоду на 20%";

        DescriptionItems.hpHorseHp = "При кожному ударі витягує максимальне здоров'я супротивника (від 15% недостатнього здоров'я) і відновлює 70% від отриманого (-70% збитків)";
        DescriptionItems.agHorseHp = "+42% спритність,-30% здоров'я";
        DescriptionItems.dmgHorseHp = "Кожен удар збільшує здоров'я (від 23% шкоди)";
        DescriptionItems.hpHorseAg = "Противник замість відновлення здоров'я отримує половину шкоди від належного лікування";
        DescriptionItems.agHorseAg = "Уповільнює коней";
        DescriptionItems.dmgHorseAg = "При кожному промаху збільшує шкоду героя на 24%, при попаданні скидає бонус";
        DescriptionItems.hpHorseDmg = "Кожен удар завдає собі шкоди\n(від 14% втрат)\nі противнику\n(від 7% максимального здоров'я героя)";
        DescriptionItems.agHorseDmg = "+42% спритність,\n-30% шкоди";
        DescriptionItems.dmgHorseDmg = "При кожній сутичці завдає шкоди (від 12% шкоди противника)";

        DescriptionItems.hpSpearHp = "Збільшує спритність\n(від 6% недостатнього здоров'я)";
        DescriptionItems.agSpearHp = "При здоров'ї менше спритності збільшує спритність (від 35% спритності)";
        DescriptionItems.dmgSpearHp = "+42% шкоди,\n-30% здоров'я";
        DescriptionItems.hpSpearAg = "Після першого промаху лікує противника і героя (від 30% різниці максимального здоров'я та спритності героя";
        DescriptionItems.agSpearAg = "Регенерація здоров'я\n(від % шкоди противника),\nякщо здоров'я максимальне, збільшує його значення в 1.5 рази швидше";
        DescriptionItems.dmgSpearAg = "+42% шкоди,\n-30% спритності";
        DescriptionItems.hpSpearDmg = "Дає броню, яка зменшує шкоду в одиницях (від 7% поточного здоров'я)";
        DescriptionItems.agSpearDmg = "На 32-й секунді прирівнює здоров'я противника до шкоди героя + 1, якщо здоров'я вище за шкоду";
        DescriptionItems.dmgSpearDmg = "Кожне друге зіткнення пропускається";
        DescriptionItems.HideButtonDes();
    }
    public void TranslateGerman(bool a)
    {
        PlayerPrefs.SetInt("Language", 3);
        if (a) { TypeSoundScript.PlayTypeSound(); }
        ChangeFontForLanguage("Noto");
        returnText.fontSize = 50f;
        goOn.fontSize = 50f;
        restart.SetText("Neu starten");
        goOn.SetText("Mach weiter");
        goOut.SetText("Hinausgehen");
        other.SetText("Sonstiges");
        characters.SetText("Figuren");
        language.SetText("Sprache");
        returnText.SetText("Zurückkehren");
        blockAd.SetText("<3");
        MenuOtherScript.soundOff = "Ton: aus";
        MenuOtherScript.soundOn = "Ton: an";
        if (AudioListener.volume == 1)
        {
            sound.SetText(MenuOtherScript.soundOn);
        }
        else
        {
            sound.SetText(MenuOtherScript.soundOff);
        }
        aboutGame.SetText("Über Spiel");
        aboutGameText.SetText("Spielanleitung\n" +
"Zu Beginn des Spiels hat der Held 3 zufällige Gegenstände mit eigenen Werten und Eigenschaften, der erste ist Gesundheit, der zweite ist Beweglichkeit, der dritte ist Schaden, indem Sie auf jeden klicken, können Sie seine Eigenschaften herausfinden. Feindliche Objekte sind rechts sichtbar. Wenn Sie glauben, dass der Feind nicht besiegt werden kann, drücken Sie die Sprungtaste, die den Feind überspringt. Nach einiger Zeit des Laufens kollidiert der Held mit dem Feind, und dann beginnt ein automatischer Kampf, in dem Sie dem Feind zusätzlichen Schaden zufügen können. Nach dem Sieg können Sie einen der Gegenstände des Gegners auswählen oder Ihren eigenen verbessern\n\n" +
"Artikelmerkmale\n" +
"Zu Beginn des Kampfes funktionieren zunächst Punkte zur Verbesserung und Reduzierung der Indikatoren, dann der Rest (sie widersprechen sich nicht) und am Ende der Ausgleich der Gesundheit.\n" +
"Beim Reflektieren wird der Effekt aus dem Gesicht des Reflektierenden berechnet, der Kot wird nicht reflektiert. Wenn sie reflektiert wird, ändert sich Agilität nicht\n\n" +
"Beweglichkeit\n" +
"Vor der Kollision wird der Wert der imaginären Geschicklichkeit genommen, der gleich dem Beweglichkeitswert + der Summe der Beweglichkeit bei Fehlschlägen ist. Wer mehr imaginäre Geschicklichkeit hat – man schlägt.\n\n" +
"Gleichgewicht\n" +
"Perfekt. (Die Spielbalance hat die Hälfte der Zeit für die Erstellung des Spiels in Anspruch genommen.)\n\n" +
"Beim Drücken fliegt etwas\n" +
"Dieses Etwas verursacht Schaden ab 4 % der maximalen Gesundheit\n\n" +
"Der zweite Teil?\n" +
"Wird sein\n\n" +
"Parzelle\n" +
"Ich denke, es ist besser, es nicht zu tun, als es schlecht zu machen. Kommt im nächsten Teil!\n\n" +
"Wenn Sie einen Fehler oder einen Grammatikfehler finden, schreiben Sie mir bitte, ich werde Ihnen sehr dankbar sein: seredimm@gmail.com\n");
        aboutMe.SetText("Über mich");
        aboutMeText.SetText("Ich bin ein Ukrainer, der vor dem Krieg 8 Jahre lang Illustrationen gezeichnet hat und plante, Spiele zu erstellen, dank all der Unterstützung, die von Ihnen in die Ukraine kommt, kann ich meine Arbeit fortsetzen, danke.\n\n Dies ist mein erstes Spiel, bei dem ich zum ersten Mal Animationen gezeichnet und zum ersten Mal einen Code für die Idee des Gameplays erstellt habe, die ich vor 4 Jahren hatte.\n\n");
        hero2.SetText("Ruft beim Drücken die mächtige Kraft eines Gefieders");
        hero3.SetText("Jeder Treffer erhöht den verursachten Schaden um 0.5% bis zum Tod");

        DescriptionItems.hpShieldHp = "Erhöht fehlende Gesundheit (um 200 % der Beweglichkeit des Gegners)";
        DescriptionItems.agShieldHp = "Stellt nach jedem Treffer Gesundheit bis zu 85 % Beweglichkeit wieder her";
        DescriptionItems.dmgShieldHp = "Gleicht die maximale Gesundheit des Helden und Feindes dem Durchschnitt an und frischt die Gesundheit des Helden auf";
        DescriptionItems.hpShieldAg = "+42 % Gesundheit, -30 % Beweglichkeit";
        DescriptionItems.agShieldAg = "Werfen Sie ein Messer, das vergiftet (durch % der Beweglichkeit des Feindes)";
        DescriptionItems.dmgShieldAg = "Der erste erfolgreiche Treffer verursacht 250 % Schaden und reduziert danach den Schaden des Helden auf 50 %";
        DescriptionItems.hpShieldDmg = "+42 % Gesundheit, -30 % Schaden";
        DescriptionItems.agShieldDmg = "Reduziert % des gesamten erlittenen Schadens (um die %-Differenz zwischen Schaden und Beweglichkeit)";
        DescriptionItems.dmgShieldDmg = "Der erste erhaltene Schaden mit Effekten wird an den Feind weitergeleitet. Reduziert den Schaden um 20 %";

        DescriptionItems.hpHorseHp = "Entzieht mit jedem Treffer die maximale Gesundheit des Feindes (von 15 % der fehlenden Gesundheit) und stellt 70 % der erhaltenen Gesundheit wieder her (-70 % Schaden).";
        DescriptionItems.agHorseHp = "+42 % Beweglichkeit, -30 % Gesundheit";
        DescriptionItems.dmgHorseHp = "Jeder Treffer erhöht die Gesundheit (um 23 % Schaden)";
        DescriptionItems.hpHorseAg = "Anstatt Gesundheit wiederherzustellen, erleidet der Gegner den halben Schaden der beabsichtigten Heilung";
        DescriptionItems.agHorseAg = "Verlangsamt Pferde";
        DescriptionItems.dmgHorseAg = "Jeder Fehlschuss erhöht den Schaden des Helden um 24 % und setzt den Trefferbonus zurück";
        DescriptionItems.hpHorseDmg = "Jeder Treffer verursacht Selbstschaden (um 14 % Schaden) und den Feind (um 7 % der maximalen Gesundheit des Helden).";
        DescriptionItems.agHorseDmg = "+42 % Beweglichkeit, -30 % Schaden";
        DescriptionItems.dmgHorseDmg = "Verursacht bei jeder Kollision Schaden (ab 12 % des gegnerischen Schadens)";

        DescriptionItems.hpSpearHp = "Erhöht die Agilität (um 6 % der fehlenden Gesundheit)";
        DescriptionItems.agSpearHp = "Wenn Gesundheit weniger Agilität die Menge an Agilität erhöht (um 35 % Agilität)";
        DescriptionItems.dmgSpearHp = "+42 % Schaden, -30 % Gesundheit";
        DescriptionItems.hpSpearAg = "Heilt nach dem ersten Fehlschlag Gegner und Helden (ab 30 % der Differenz zwischen maximaler Gesundheit und Beweglichkeit des Helden)";
        DescriptionItems.agSpearAg = "Gesundheitsregeneration (durch % des feindlichen Schadens), wenn die Gesundheit maximal ist, erhöht sich der Wert 1,5-mal schneller";
        DescriptionItems.dmgSpearAg = "+42 % Schaden, -30 % Beweglichkeit";
        DescriptionItems.hpSpearDmg = "Gewährt Rüstung, die den Schaden in Einheiten reduziert (um 7 % der aktuellen Gesundheit)";
        DescriptionItems.agSpearDmg = "In der 32. Sekunde ist die Gesundheit des Feindes gleich dem Schaden des Helden + 1, wenn die Gesundheit höher ist als der Schaden";
        DescriptionItems.dmgSpearDmg = "Jeweils eine zweite Kollision wird übersprungen";
        DescriptionItems.HideButtonDes();
    }
    public void TranslateFrench(bool a)
    {
        PlayerPrefs.SetInt("Language", 4);
        if (a) { TypeSoundScript.PlayTypeSound(); }
        ChangeFontForLanguage("Noto");
        returnText.fontSize = 50f;
        goOn.fontSize = 50f;
        restart.SetText("Redémarrer");
        goOn.SetText("Continue");
        goOut.SetText("Sortir");
        other.SetText("Autre");
        characters.SetText("Personnages");
        language.SetText("Langue");
        returnText.SetText("Revenir");
        blockAd.SetText("<3");
        MenuOtherScript.soundOff = "Son : Désactivé";
        MenuOtherScript.soundOn = "Son : Activé";
        if (AudioListener.volume == 1)
        {
            sound.SetText(MenuOtherScript.soundOn);
        }
        else
        {
            sound.SetText(MenuOtherScript.soundOff);
        }
        aboutGame.SetText("À propos du jeu");
        aboutGameText.SetText("Comment jouer\n" +
"Au début du jeu, le héros dispose de 3 objets aléatoires avec leurs propres valeurs et propriétés, le premier est la santé, le second est l'agilité, le troisième est les dégâts, en cliquant sur chacun vous pourrez découvrir ses propriétés. Les objets ennemis sont visibles à droite. Si vous pensez que l'ennemi ne peut pas être vaincu, appuyez sur le bouton de saut, qui sautera l'ennemi. Après un certain temps de course, le héros entrera en collision avec l'ennemi, puis une bataille automatique commencera, au cours de laquelle vous pourrez infliger des dégâts supplémentaires à l'ennemi. Après la victoire, vous pouvez choisir l'un des objets de l'adversaire ou améliorer le vôtre\n\n" +
"Caractéristiques de l'article\n" +
"Au début de la bataille, tout d'abord, les éléments d'amélioration et de réduction des indicateurs fonctionnent, puis le reste (ils ne sont pas en conflit), et à la fin, l'égalisation de la santé.\n" +
"Lorsqu'il est réfléchi, l'effet est calculé à partir du visage de celui qui réfléchit, le caca n'est pas réfléchi. Lorsqu'elle est réfléchie, l'agilité ne change pas\n\n" +
"Agilité\n" +
"Avant la collision, la valeur de dextérité imaginaire est prise, qui est égale à la valeur d'agilité + la somme de l'agilité sur les ratés. Celui qui a plus de dextérité imaginaire - un bat.\n\n" +
"Solde\n" +
"Parfait. (L'équilibre du jeu a pris la moitié du temps de création du jeu)\n\n" +
"Lorsqu'il est pressé, quelque chose vole\n" +
"Ce quelque chose inflige des dégâts à partir de 4% de la santé maximale\n\n" +
"La seconde partie?\n" +
"Sera\n\n" +
"Terrain\n" +
"Je pense qu'il vaut mieux ne pas le faire que de le faire mal. Sera dans la prochaine partie !\n\n" +
"Si vous trouvez un bug ou une erreur grammaticale, écrivez-moi, je vous en serai très reconnaissant : seredimm@gmail.com\n");
        aboutMe.SetText("À propos de moi");
        aboutMeText.SetText("Je suis un Ukrainien qui dessinait des illustrations depuis 8 ans avant la guerre et prévoyait de créer des jeux, grâce à tout le soutien, vient de vous en Ukraine, je peux continuer à faire mon travail, merci.\n\n C'est mon premier jeu où j'ai d'abord dessiné une animation et pour la première fois j'ai créé un code pour l'idée du gameplay, que j'ai imaginé il y a 4 ans.\n\n");
        hero2.SetText("Lorsqu'il est pressé, appelle à la puissance puissante d'une plume");
        hero3.SetText("Chaque coup augmente tous les dégâts infligés de 0.5%, jusqu'à la mort");

        DescriptionItems.hpShieldHp = "Augmente la santé manquante (de 200% l'agilité de l'ennemi)";
        DescriptionItems.agShieldHp = "Après chaque coup, restaure la santé jusqu'à 85% d'agilité";
        DescriptionItems.dmgShieldHp = "Égale la santé maximale du héros et de l'ennemi à la moyenne et rafraîchit la santé du héros";
        DescriptionItems.hpShieldAg = "+42 % de santé, -30 % d'agilité";
        DescriptionItems.agShieldAg = "Lancer un couteau qui empoisonne (par % d'agilité de l'ennemi)";
        DescriptionItems.dmgShieldAg = "Le premier coup réussi inflige 250% de dégâts, après quoi il réduit les dégâts du héros à 50%";
        DescriptionItems.hpShieldDmg = "+42 % de santé, -30 % de dégâts";
        DescriptionItems.agShieldDmg = "Réduit le % de tous les dégâts subis (par le % de différence entre les dégâts et l'agilité)";
        DescriptionItems.dmgShieldDmg = "Le premier dommage reçu avec effets est redirigé vers l'ennemi. Réduit les dégâts de 20%";

        DescriptionItems.hpHorseHp = "À chaque coup, draine la santé maximale de l'ennemi (à partir de 15 % de la santé manquante) et restaure 70 % de la santé reçue (-70 % de dégâts)";
        DescriptionItems.agHorseHp = "+42 % d'agilité, -30 % de santé";
        DescriptionItems.dmgHorseHp = "Chaque coup augmente la santé (de 23 % de dégâts)";
        DescriptionItems.hpHorseAg = "L'adversaire au lieu de restaurer la santé subit la moitié des dégâts de la guérison prévue";
        DescriptionItems.agHorseAg = "Ralentit les chevaux";
        DescriptionItems.dmgHorseAg = "Chaque raté augmente les dégâts du héros de 24%, réinitialise le bonus en cas de coup";
        DescriptionItems.hpHorseDmg = "Chaque coup inflige des dégâts à soi-même (de 14 % de dégâts) et à l'ennemi (de 7 % de la santé maximale du héros)";
        DescriptionItems.agHorseDmg = "+42 % d'agilité, -30 % de dégâts";
        DescriptionItems.dmgHorseDmg = "Inflige des dégâts à chaque collision (à partir de 12 % des dégâts ennemis)";

        DescriptionItems.hpSpearHp = "Augmente l'agilité (de 6% de la santé manquante)";
        DescriptionItems.agSpearHp = "Lorsque la santé moins d'agilité augmente la quantité d'agilité (de 35% d'agilité)";
        DescriptionItems.dmgSpearHp = "+42 % de dégâts, -30 % de santé";
        DescriptionItems.hpSpearAg = "Après le premier échec, soigne l'ennemi et le héros (à partir de 30 % de la différence entre la santé et l'agilité maximales du héros)";
        DescriptionItems.agSpearAg = "La régénération de la santé (en % des dégâts de l'ennemi), si la santé est au maximum, augmente sa valeur 1,5 fois plus vite";
        DescriptionItems.dmgSpearAg = "+42 % de dégâts, -30 % d'agilité";
        DescriptionItems.hpSpearDmg = "Confère une armure qui réduit les dégâts dans les unités (de 7% de la santé actuelle)";
        DescriptionItems.agSpearDmg = "A la 32ème seconde, la santé de l'ennemi est égale aux dégâts du héros + 1 si la santé est supérieure aux dégâts";
        DescriptionItems.dmgSpearDmg = "Chaque seconde collision est ignorée";
        DescriptionItems.HideButtonDes();
    }
    public void TranslateSpanish(bool a)
    {
        PlayerPrefs.SetInt("Language", 5);
        if (a) { TypeSoundScript.PlayTypeSound(); }
        ChangeFontForLanguage("Noto");
        returnText.fontSize = 50f;
        goOn.fontSize = 50f;
        restart.SetText("Reiniciar");
        goOn.SetText("Continuar");
        goOut.SetText("Salir");
        other.SetText("Otro");
        characters.SetText("Caracteres");
        language.SetText("Idioma");
        returnText.SetText("Devolver");
        blockAd.SetText("<3");
        MenuOtherScript.soundOff = "Sonido: apagado";
        MenuOtherScript.soundOn = "Sonido: encendido";
        if (AudioListener.volume == 1)
        {
            sound.SetText(MenuOtherScript.soundOn);
        }
        else
        {
            sound.SetText(MenuOtherScript.soundOff);
        }
        aboutGame.SetText("Sobre el juego");
        aboutGameText.SetText("Cómo jugar\n" +
"Al comienzo del juego, el héroe tiene 3 elementos aleatorios con sus propios valores y propiedades, el primero es salud, el segundo es agilidad, el tercero es daño, al hacer clic en cada uno puedes conocer sus propiedades. Los objetos enemigos son visibles a la derecha. Si crees que el enemigo no puede ser derrotado, presiona el botón de salto, que saltará al enemigo. Después de un tiempo de correr, el héroe chocará con el enemigo y luego comenzará una batalla automática, durante la cual puedes arrojar daño adicional sobre el enemigo. Después de la victoria, puedes elegir uno de los elementos del oponente o mejorar el tuyo.\n\n" +
"Características del artículo\n" +
"Al comienzo de la batalla, en primer lugar, los elementos de mejora y reducción de indicadores funcionan, luego el resto (no entran en conflicto) y, al final, la ecualización de la salud.\n" +
"Cuando se refleja, el efecto se calcula a partir de la cara del que refleja, la caca no se refleja. Cuando se refleja, la agilidad no cambia.\n\n" +
"Agilidad\n" +
"Antes de la colisión, se toma el valor de la destreza imaginaria, que es igual al valor de la agilidad + la suma de la agilidad en los fallos. Quien tiene más destreza imaginaria, uno gana.\n\n" +
"Balance\n" +
"Perfecto. (El equilibrio del juego tomó la mitad del tiempo de hacer el juego)\n\n" +
"Cuando se presiona, algo vuela\n" +
"Este algo inflige daño del 4% de la salud máxima\n\n" +
"¿La segunda parte?\n" +
"Estarán\n\n" +
"Gráfico\n" +
"Creo que es mejor no hacerlo que hacerlo mal. Será en la próxima parte!\n\n" +
"Si encuentra un error o error gramatical, escríbame, se lo agradeceré mucho: seredimm@gmail.com\n");
        aboutMe.SetText("Sobre mí");
        aboutMeText.SetText("Soy un ucraniano que había estado dibujando ilustraciones durante 8 años antes de la guerra y planeaba crear juegos, gracias a todo el apoyo, viene de ustedes a Ucrania, puedo seguir haciendo mi trabajo, gracias.\n\nEste es mi primer juego en el que primero dibujé animación y por primera vez hice un código para la idea del juego, que se me ocurrió hace 4 años.\n\n");
        hero2.SetText("Cuando se presiona, llama al gran poder de un emplumado");
        hero3.SetText("Cada golpe aumenta todo el daño infligido en un 0.5%, hasta la muerte.");

        DescriptionItems.hpShieldHp = "Aumenta la salud faltante (en un 200% la agilidad del enemigo)";
        DescriptionItems.agShieldHp = "Después de cada golpe, restaura la salud hasta un 85% de agilidad";
        DescriptionItems.dmgShieldHp = "Iguala la salud máxima del héroe y del enemigo al promedio y refresca la salud del héroe";
        DescriptionItems.hpShieldAg = "+42% de salud, -30% de agilidad";
        DescriptionItems.agShieldAg = "Lanza un cuchillo que envenena (por % de agilidad del enemigo)";
        DescriptionItems.dmgShieldAg = "El primer golpe exitoso inflige un 250 % de daño, después de lo cual reduce el daño del héroe al 50 %.";
        DescriptionItems.hpShieldDmg = "+42% de salud, -30% de daño";
        DescriptionItems.agShieldDmg = "Reduce el % de todo el daño recibido (por el % de diferencia entre daño y agilidad)";
        DescriptionItems.dmgShieldDmg = "El primer daño recibido con efectos se redirige al enemigo. Reduce el daño en un 20%";

        DescriptionItems.hpHorseHp = "Con cada golpe, drena la salud máxima del enemigo (del 15 % de la salud faltante) y restaura el 70 % de la recibida (-70 % de daño)";
        DescriptionItems.agHorseHp = "+42% de agilidad, -30% de salud";
        DescriptionItems.dmgHorseHp = "Cada golpe aumenta la salud (en un 23% de daño)";
        DescriptionItems.hpHorseAg = "El oponente en lugar de restaurar la salud recibe la mitad del daño de la curación prevista.";
        DescriptionItems.agHorseAg = "Ralentiza a los caballos";
        DescriptionItems.dmgHorseAg = "Cada fallo aumenta el daño del héroe en un 24%, restablece la bonificación al golpear";
        DescriptionItems.hpHorseDmg = "Cada golpe inflige daño propio (en un 14 % de daño) y al enemigo (en un 7 % de la salud máxima del héroe)";
        DescriptionItems.agHorseDmg = "+42% agilidad, -30% daño";
        DescriptionItems.dmgHorseDmg = "Inflige daño con cada colisión (del 12% del daño enemigo)";

        DescriptionItems.hpSpearHp = "Aumenta la agilidad (en un 6% de la salud que falta)";
        DescriptionItems.agSpearHp = "Cuando la salud menos agilidad aumenta la cantidad de agilidad (en un 35% de agilidad)";
        DescriptionItems.dmgSpearHp = "+42 % de daño, -30 % de salud";
        DescriptionItems.hpSpearAg = "Después del primer fallo, cura al enemigo y al héroe (del 30 % de la diferencia entre la salud y la agilidad máximas del héroe)";
        DescriptionItems.agSpearAg = "Regeneración de salud (por % del daño del enemigo), si la salud está al máximo, aumenta su valor 1,5 veces más rápido";
        DescriptionItems.dmgSpearAg = "+42% daño, -30% agilidad";
        DescriptionItems.hpSpearDmg = "Otorga armadura que reduce el daño en unidades (en un 7% de la salud actual)";
        DescriptionItems.agSpearDmg = "En el segundo 32, la salud del enemigo es igual al daño del héroe + 1 si la salud es mayor que el daño";
        DescriptionItems.dmgSpearDmg = "Cada una segunda colisión se salta";
        DescriptionItems.HideButtonDes();
    }
    public void TranslateItalian(bool a)
    {
        PlayerPrefs.SetInt("Language", 6);
        if (a) { TypeSoundScript.PlayTypeSound(); }
        ChangeFontForLanguage("Noto");
        returnText.fontSize = 50f;
        goOn.fontSize = 50f;
        restart.SetText("Ricomincia");
        goOn.SetText("Continua");
        goOut.SetText("Esci");
        other.SetText("Altro");
        characters.SetText("Personaggi");
        language.SetText("Lingua");
        returnText.SetText("Ritorno");
        blockAd.SetText("<3");
        MenuOtherScript.soundOff = "Audio Disattivato";
        MenuOtherScript.soundOn = "Audio: Acceso";
        if (AudioListener.volume == 1)
        {
            sound.SetText(MenuOtherScript.soundOn);
        }
        else
        {
            sound.SetText(MenuOtherScript.soundOff);
        }
        aboutGame.SetText("A proposito di gioco");
        aboutGameText.SetText("Come giocare\n" +
"All'inizio del gioco, l'eroe ha 3 oggetti casuali con i propri valori e proprietà, il primo è la salute, il secondo è l'agilità, il terzo è il danno, cliccando su ognuno puoi scoprirne le proprietà. Gli oggetti nemici sono visibili a destra. Se pensi che il nemico non possa essere sconfitto, premi il pulsante di salto, che salterà il nemico. Dopo un po 'di tempo, l'eroe si scontrerà con il nemico, quindi inizierà una battaglia automatica, durante la quale puoi causare danni aggiuntivi sul nemico. Dopo la vittoria, puoi scegliere uno degli oggetti dell'avversario o migliorare il tuo\n\n" +
"Caratteristiche dell'oggetto\n" +
"All'inizio della battaglia, prima di tutto, funzionano gli elementi di miglioramento e riduzione degli indicatori, poi il resto (non sono in conflitto) e alla fine, l'equalizzazione della salute.\n" +
"Quando viene riflesso, l'effetto viene calcolato dalla faccia di colui che riflette, la cacca non viene riflessa. Se riflessa, l'agilità non cambia\n\n" +
"Agilità\n" +
"Prima della collisione, viene preso il valore della destrezza immaginaria, che è uguale al valore dell'agilità + la somma dell'agilità sugli errori. Chi ha più destrezza immaginaria - si batte.\n\n" +
"Equilibrio\n" +
"Perfetto. (Il bilanciamento del gioco ha richiesto metà del tempo necessario per realizzare il gioco)\n\n" +
"Quando viene premuto, qualcosa vola\n" +
"Questo qualcosa infligge danni dal 4% della salute massima\n\n" +
"La seconda parte?\n" +
"Sarà\n\n" +
"Complotto\n" +
"Penso che sia meglio non farlo che farlo male. Sarà nella prossima parte!\n\n" +
"Se trovi un bug o un errore grammaticale, scrivimi, te ne sarò molto grato: seredimm@gmail.com\n");
        aboutMe.SetText("Su di me");
        aboutMeText.SetText("Sono un ucraino che disegnava illustrazioni per 8 anni prima della guerra e progettava di creare giochi, grazie a tutto il supporto, viene da te in Ucraina, posso continuare a fare il mio lavoro, grazie.\n\n Questo è il mio primo gioco in cui ho disegnato per la prima volta l'animazione e per la prima volta ho creato un codice per l'idea del gameplay, che mi è venuto in mente 4 anni fa.\n\n");
        hero2.SetText("Quando viene premuto, richiama il potente potere di un piumato");
        hero3.SetText("Ogni colpo aumenta tutti i danni inflitti dell'0.5%, fino alla morte");

        DescriptionItems.hpShieldHp = "Aumenta la salute mancante (del 200% l'agilità del nemico)";
        DescriptionItems.agShieldHp = "Dopo ogni colpo, ripristina la salute fino all'85% di agilità";
        DescriptionItems.dmgShieldHp = "Eguaglia la salute massima dell'eroe e del nemico alla media e aggiorna la salute dell'eroe";
        DescriptionItems.hpShieldAg = "+42% salute, -30% agilità";
        DescriptionItems.agShieldAg = "Lancia un coltello che avvelena (del % di agilità del nemico)";
        DescriptionItems.dmgShieldAg = "Il primo colpo riuscito infligge il 250% di danni, dopodiché riduce il danno dell'eroe al 50%";
        DescriptionItems.hpShieldDmg = "+42% salute, -30% danno";
        DescriptionItems.agShieldDmg = "Riduce la % di tutti i danni subiti (della differenza % tra danno e agilità)";
        DescriptionItems.dmgShieldDmg = "Il primo danno ricevuto con effetti viene reindirizzato al nemico. Riduce i danni del 20%";

        DescriptionItems.hpHorseHp = "Ad ogni colpo, drena la salute massima del nemico (dal 15% della salute mancante) e ripristina il 70% della salute ricevuta (-70% di danno)";
        DescriptionItems.agHorseHp = "+42% agilità, -30% salute";
        DescriptionItems.dmgHorseHp = "Ogni colpo aumenta la salute (del 23% di danno)";
        DescriptionItems.hpHorseAg = "L'avversario invece di ripristinare la salute subisce la metà dei danni della guarigione prevista";
        DescriptionItems.agHorseAg = "Rallenta i cavalli";
        DescriptionItems.dmgHorseAg = "Ogni mancanza aumenta il danno dell'eroe del 24%, ripristina il bonus al colpo";
        DescriptionItems.hpHorseDmg = "Ogni colpo infligge danno personale (del 14% dei danni) e del nemico (del 7% della salute massima dell'eroe)";
        DescriptionItems.agHorseDmg = "+42% di agilità, -30% di danno";
        DescriptionItems.dmgHorseDmg = "Infligge danni a ogni collisione (dal 12% del danno nemico)";

        DescriptionItems.hpSpearHp = "Aumenta l'agilità (del 6% della salute mancante)";
        DescriptionItems.agSpearHp = "Quando salute, meno agilità aumenta la quantità di agilità (del 35% di agilità)";
        DescriptionItems.dmgSpearHp = "+42% danni, -30% salute";
        DescriptionItems.hpSpearAg = "Dopo il primo errore, cura il nemico e l'eroe (dal 30% della differenza tra la salute massima e l'agilità dell'eroe)";
        DescriptionItems.agSpearAg = "La rigenerazione della salute (della % del danno nemico), se la salute è al massimo, aumenta il suo valore 1,5 volte più velocemente";
        DescriptionItems.dmgSpearAg = "+42% danno, -30% agilità";
        DescriptionItems.hpSpearDmg = "Fornisce un'armatura che riduce i danni alle unità (del 7% della salute attuale)";
        DescriptionItems.agSpearDmg = "Al 32° secondo, la salute del nemico è pari al danno dell'eroe + 1 se la salute è superiore al danno";
        DescriptionItems.dmgSpearDmg = "Ogni una seconda collisione viene saltata";
        DescriptionItems.HideButtonDes();
    }
    public void TranslateChineseSimpli(bool a)
    {
        PlayerPrefs.SetInt("Language", 7);
        if (a) { TypeSoundScript.PlayTypeSound(); }
        ChangeFontForLanguage("NotoC");
        returnText.fontSize = 70f;
        goOn.fontSize = 70f;
        restart.SetText("重新开始");
        goOn.SetText("继续");
        goOut.SetText("出去");
        other.SetText("其他");
        characters.SetText("人物");
        language.SetText("语");
        returnText.SetText("返回");
        blockAd.SetText("<3");
        MenuOtherScript.soundOff = "声音：关闭";
        MenuOtherScript.soundOn = "声音：开";
        if (AudioListener.volume == 1)
        {
            sound.SetText(MenuOtherScript.soundOn);
        }
        else
        {
            sound.SetText(MenuOtherScript.soundOff);
        }
        aboutGame.SetText("关于游戏");
        aboutGameText.SetText("怎么玩\n" +
"游戏开始时，英雄有3个随机物品，各有自己的数值和属性，第一个是生命值，第二个是敏捷，第三个是伤害，点击每一个就可以知道它的属性。 敌人物体在右侧可见。 如果您认为敌人无法被击败，请按下跳跃按钮，这将跳过敌人。 奔跑一段时间后，英雄会与敌人发生碰撞，然后开始自动战斗，在此期间你可以对敌人造成额外伤害。 胜利后，可以选择对方的物品之一，也可以提升自己的物品\n\n" +
"物品特点\n" +
"在战斗开始时，首先，改善和减少指标的项目起作用，然后是其余的（它们不冲突），最后是健康均衡。\n" +
"反射时，根据反射者的脸计算效果，便便不反射。 反射时，敏捷不会改变\n\n" +
"敏捷\n" +
"碰撞前取虚灵巧值，等于敏捷值+失手敏捷之和。 谁有更多的想象灵巧 - 一个节拍。\n\n" +
"平衡\n" +
"完美。（游戏平衡花费了制作游戏的一半时间）\n\n" +
"按下时，有东西飞了\n" +
"这个东西会造成 4% 最大生命值的伤害\n\n" +
"第二部分？\n" +
"将会\n\n" +
"阴谋\n" +
"我认为最好不要这样做，而不是做得不好。 将在下一部分！\n\n" +
"如果您发现错误或语法错误，请写信给我，我将非常感激：seredimm@gmail.com\n");
        aboutMe.SetText("关于我");
        aboutMeText.SetText("我是乌克兰人，战前已经画了8年插画，打算做游戏，感谢大家的支持，从你们来到乌克兰，我可以继续做我的工作，谢谢。\n\n 这是我第一次绘制动画的第一款游戏，也是我第一次为游戏的想法编写代码，这是我 4 年前提出的。\n\n");
        hero2.SetText("按下时，召唤出羽毛的强大力量");
        hero3.SetText("每次命中都会使所有造成的伤害提高 0.5%，直到死亡");

        DescriptionItems.hpShieldHp = "增加已损失的生命值（增加 200% 敌人的敏捷）)";
        DescriptionItems.agShieldHp = "每次击中后，恢复生命值最高 85% 敏捷";
        DescriptionItems.dmgShieldHp = "使英雄和敌人的最大生命值等于平均值并刷新英雄的生命值";
        DescriptionItems.hpShieldAg = "+42% 生命值，-30% 敏捷";
        DescriptionItems.agShieldAg = "投掷有毒的刀（按敌人的敏捷百分比）";
        DescriptionItems.dmgShieldAg = "第一次成功命中造成 250% 伤害，之后将英雄的伤害降低至 50%";
        DescriptionItems.hpShieldDmg = "+42% 生命值，-30% 伤害";
        DescriptionItems.agShieldDmg = "减少所有受到伤害的百分比（伤害和敏捷之间的百分比差异）";
        DescriptionItems.dmgShieldDmg = "第一次收到的带有效果的伤害会重定向到敌人身上。 减少20%的伤害";

        DescriptionItems.hpHorseHp = "每次击中都会消耗敌人的最大生命值（从已损失生命值的 15% 开始）并恢复所受伤害的 70%（-70% 伤害）";
        DescriptionItems.agHorseHp = "+42% 敏捷，-30% 生命值";
        DescriptionItems.dmgHorseHp = "每次命中都会增加生命值（伤害提高 23%）";
        DescriptionItems.hpHorseAg = "对手没有恢复健康，而是受到预期治疗的一半伤害";
        DescriptionItems.agHorseAg = "使马减速";
        DescriptionItems.dmgHorseAg = "每次失手都会增加英雄24%的伤害，重置命中加成";
        DescriptionItems.hpHorseDmg = "每次命中都会造成自身伤害（14% 伤害）和敌人（英雄最大生命值的 7%）";
        DescriptionItems.agHorseDmg = "+42% 敏捷，-30% 伤害";
        DescriptionItems.dmgHorseDmg = "每次碰撞造成伤害（来自敌人伤害的 12%）";

        DescriptionItems.hpSpearHp = "提高敏捷性（损失生命值的 6%）";
        DescriptionItems.agSpearHp = "当生命值减少时敏捷增加敏捷量（提高 35% 敏捷）";
        DescriptionItems.dmgSpearHp = "+42% 伤害，-30% 生命值";
        DescriptionItems.hpSpearAg = "在第一次失手后，治疗敌人和英雄（从英雄最大生命值和敏捷之间的 30% 差异）";
        DescriptionItems.agSpearAg = "生命恢复（按敌人伤害的百分比），如果生命值达到最大值，则其值增加 1.5 倍";
        DescriptionItems.dmgSpearAg = "+42% 伤害，-30% 敏捷";
        DescriptionItems.hpSpearDmg = "提供减少单位伤害的护甲（减少当前生命值的 7%）";
        DescriptionItems.agSpearDmg = "第32秒，敌方生命值等于英雄伤害+1，如果生命值高于伤害";
        DescriptionItems.dmgSpearDmg = "每次第二次碰撞都会被跳过";
        DescriptionItems.HideButtonDes();
    }
    public void TranslateJapanese(bool a)
    {
        PlayerPrefs.SetInt("Language", 8);
        if (a) { TypeSoundScript.PlayTypeSound(); }
        ChangeFontForLanguage("NotoJ");
        returnText.fontSize = 70f;
        goOn.fontSize = 70f;
        restart.SetText("再起動");
        goOn.SetText("続ける");
        goOut.SetText("外出");
        other.SetText("他の");
        characters.SetText("キャラクター");
        language.SetText("言語");
        returnText.SetText("戻る");
        blockAd.SetText("<3");
        MenuOtherScript.soundOff = "サウンド: オフ";
        MenuOtherScript.soundOn = "サウンド: オン";
        if (AudioListener.volume == 1)
        {
            sound.SetText(MenuOtherScript.soundOn);
        }
        else
        {
            sound.SetText(MenuOtherScript.soundOff);
        }
        aboutGame.SetText("ゲームについて");
        aboutGameText.SetText("遊び方\n" +
"ゲームの開始時に、ヒーローは独自の値とプロパティを持つ 3 つのランダムなアイテムを持っています。1 つ目は健康、2 つ目は敏捷性、3 つ目はダメージです。それぞれをクリックすると、そのプロパティを見つけることができます。 右側に敵のオブジェクトが表示されます。 倒せないと思ったらジャンプボタンを押すと敵を飛ばします。 しばらく走った後、ヒーローが敵と衝突し、自動戦闘が開始され、その間に敵に追加のダメージを与えることができます。 勝利後、相手のアイテムを1つ選択するか、自分のアイテムを改善できます\n\n" +
"アイテムの特徴\n" +
"戦闘の開始時に、まず指標の改善と削減の項目が機能し、次に残りの項目が機能し（それらは競合しません）、最後に健康の均等化が行われます。\n" +
"反射時は反射する方の顔から効果を計算し、うんちは反射しません。 反映時、敏捷性は変わらない\n\n" +
"機敏\n" +
"衝突の前に、想像上の器用さの値が取得されます。これは、敏捷性値 + ミス時の敏捷性の合計に等しいです。 より想像上の器用さを持っている人は誰でも-1人が勝ちます。\n\n" +
"バランス\n" +
"パーフェクト。（ゲームバランスはゲーム制作時間の半分）\n\n" +
"押すと何かが飛ぶ\n" +
"この何かは、最大ヘルスの 4% からダメージを与えます\n\n" +
"第二部？\n" +
"なる\n\n" +
"プロット\n" +
"下手にやるよりはやらないほうがいいと思います。 次のパートになります！\n\n" +
"バグや文法上の誤りを見つけた場合は、私に連絡してください。非常に感謝しています: seredimm@gmail.com\n");
        aboutMe.SetText("私について");
        aboutMeText.SetText("私はウクライナ人で、戦前に 8 年間イラストを描いていて、ゲームを作成することを計画していました。すべてのサポートのおかげで、あなたからウクライナに来て、仕事を続けることができます。ありがとうございます。\n\n これは私が最初にアニメーションを描いた最初のゲームであり、4 年前に思いついたゲームプレイのアイデアのコードを初めて作成しました。\n\n");
        hero2.SetText("押すと羽毛の強大な力を呼び起こす");
        hero3.SetText("命中するたびに、死亡するまで、すべての与えるダメージが 0.5% 増加します。");

        DescriptionItems.hpShieldHp = "不足している体力を増やします (敵の敏捷性が 200% 増加)";
        DescriptionItems.agShieldHp = "ヒットごとに、最大 85% の敏捷性で健康を回復します";
        DescriptionItems.dmgShieldHp = "ヒーローと敵の最大ヘルスを平均に等しくし、ヒーローのヘルスをリフレッシュします";
        DescriptionItems.hpShieldAg = "+42% ヘルス、-30% アジリティ";
        DescriptionItems.agShieldAg = "毒を持つナイフを投げる (% 敵の敏捷性による)";
        DescriptionItems.dmgShieldAg = "最初の成功したヒットは 250% のダメージを与え、その後、ヒーローのダメージを 50% に減らします";
        DescriptionItems.hpShieldDmg = "+42% ヘルス、-30% ダメージ";
        DescriptionItems.agShieldDmg = "すべての被ダメージの % を軽減します (ダメージと敏捷性の % の差によって)";
        DescriptionItems.dmgShieldDmg = "効果で最初に受けたダメージは敵にリダイレクトされます。 ダメージを20%軽減";

        DescriptionItems.hpHorseHp = "ヒットするたびに、敵の最大ヘルスを吸収し (失われたヘルスの 15%)、受け取ったヘルスの 70% を回復します (-70% ダメージ)。";
        DescriptionItems.agHorseHp = "+42% アジリティ、-30% ヘルス";
        DescriptionItems.dmgHorseHp = "ヒットごとに体力が増加します（23％のダメージ）";
        DescriptionItems.hpHorseAg = "対戦相手は体力を回復する代わりに、意図した回復の半分のダメージを受ける";
        DescriptionItems.agHorseAg = "馬を遅くする";
        DescriptionItems.dmgHorseAg = "ミスごとにヒーローのダメージが 24% 増加し、ヒット時のボーナスがリセットされます";
        DescriptionItems.hpHorseDmg = "ヒットごとに、自己ダメージ (14% のダメージ) と敵 (ヒーローの最大体力の 7%) を与えます。";
        DescriptionItems.agHorseDmg = "+42% 敏捷性、-30% ダメージ";
        DescriptionItems.dmgHorseDmg = "衝突ごとにダメージを与える (敵のダメージの 12% から)";

        DescriptionItems.hpSpearHp = "敏捷性が向上します (失われたヘルスの 6%)";
        DescriptionItems.agSpearHp = "敏捷性が低下すると、敏捷性が増加します (敏捷性が 35% 上昇)。";
        DescriptionItems.dmgSpearHp = "+42% ダメージ、-30% ヘルス";
        DescriptionItems.hpSpearAg = "最初のミスの後、敵とヒーローを回復します (ヒーローの最大ヘルスと敏捷性の差の 30% から)";
        DescriptionItems.agSpearAg = "体力の回復 (敵のダメージの %) は、体力が最大の場合、その値を 1.5 倍速く増加させます";
        DescriptionItems.dmgSpearAg = "+42% ダメージ、-30% 敏捷性";
        DescriptionItems.hpSpearDmg = "ユニットのダメージを軽減するアーマーを付与します (現在のヘルスの 7%)";
        DescriptionItems.agSpearDmg = "32秒目、敵の体力がヒーローのダメージ+1に等しい(体力がダメージより高い場合)";
        DescriptionItems.dmgSpearDmg = "1秒ごとの衝突がスキップされます";
        DescriptionItems.HideButtonDes();
    }
    public void TranslateKorean(bool a)
    {
        PlayerPrefs.SetInt("Language", 9);
        if (a) { TypeSoundScript.PlayTypeSound(); }
        ChangeFontForLanguage("NotoK");
        returnText.fontSize = 70f;
        goOn.fontSize = 70f;
        restart.SetText("재시작");
        goOn.SetText("계속해");
        goOut.SetText("나가");
        other.SetText("다른");
        characters.SetText("캐릭터");
        language.SetText("언어");
        returnText.SetText("반품");
        blockAd.SetText("<3");
        MenuOtherScript.soundOff = "오디오: 꺼짐";
        MenuOtherScript.soundOn = "오디오: 켜짐";
        if (AudioListener.volume == 1)
        {
            sound.SetText(MenuOtherScript.soundOn);
        }
        else
        {
            sound.SetText(MenuOtherScript.soundOff);
        }
        aboutGame.SetText("게임에 대해");
        aboutGameText.SetText("게임 방법\n" +
"게임을 시작할 때 영웅은 고유한 값과 속성을 가진 3개의 무작위 항목을 가지고 있습니다. 첫 번째는 건강, 두 번째는 민첩성, 세 번째는 피해입니다. 각 항목을 클릭하면 속성을 확인할 수 있습니다. 적 개체는 오른쪽에 표시됩니다. 적을 물리칠 수 없다고 생각되면 점프 버튼을 누르면 적을 건너뜁니다. 일정 시간 달리기 후 영웅은 적과 충돌하고 자동 전투가 시작되며 적에게 추가 피해를 줄 수 있습니다. 승리 후 상대방의 아이템 중 하나를 선택하거나 자신의 아이템을 개선할 수 있습니다.\n\n" +
"항목 기능\n" +
"전투가 시작될 때 우선 지표의 개선 및 감소 항목이 작동하고 나머지 항목(충돌하지 않음)이 작동하고 결국에는 건강의 균등화가 이루어집니다.\n" +
"반사시 반사하는 사람의 얼굴에서 효과가 계산되며, 똥은 반사되지 않습니다. 반사 시 민첩성은 변하지 않음\n\n" +
"민첩\n" +
"충돌하기 전에 민첩성 값 + 빗나간 민첩성의 합과 같은 가상의 손재주 값이 사용됩니다. 상상의 손재주가 더 많은 사람 - 한 번 이길 수 있습니다.\n\n" +
"균형\n" +
"완벽합니다.(게임 밸런스는 게임 제작 시간의 절반)\n\n" +
"누르면 뭔가 날아간다\n" +
"이것은 최대 체력의 4%에서 피해를 줍니다.\n\n" +
"두 번째 부분은?\n" +
"될거야\n\n" +
"구성\n" +
"못 하는 것보다 안 하는 게 낫다고 생각해요. 다음 편에 있습니다!\n\n" +
"버그나 문법적 실수를 발견하면 저에게 편지를 보내주세요. seredimm@gmail.com으로 매우 감사하겠습니다.\n");
        aboutMe.SetText("나에 대해서");
        aboutMeText.SetText("저는 전쟁 전에 8년 동안 일러스트레이션을 그리고 있었고 게임을 만들 계획이었던 우크라이나 사람입니다. 여러분의 지원 덕분에 우크라이나에서 계속 제 일을 할 수 있습니다. 감사합니다.\n\n 처음으로 애니메이션을 그린 게임이고 4년 전에 생각해 낸 게임 플레이 아이디어에 대한 코드를 처음으로 만들었습니다.\n\n");
        hero2.SetText("누르면 깃털의 강력한 힘을 불러냅니다.");
        hero3.SetText("공격할 때마다 죽을 때까지 모든 피해가 0.5%씩 증가합니다.");

        DescriptionItems.hpShieldHp = "잃은 체력 증가(적의 민첩성 200% 증가)";
        DescriptionItems.agShieldHp = "공격할 때마다 민첩성을 최대 85%까지 회복합니다.";
        DescriptionItems.dmgShieldHp = "최대 영웅과 적의 체력을 평균과 동일하게 하고 영웅의 체력을 새로 고칩니다.";
        DescriptionItems.hpShieldAg = "체력 +42%, 민첩성 -30%";
        DescriptionItems.agShieldAg = "독이 되는 칼을 던집니다(적의 민첩성 %만큼)";
        DescriptionItems.dmgShieldAg = "첫 번째 성공은 250%의 피해를 주고, 그 후에는 영웅의 피해를 50%로 감소시킵니다.";
        DescriptionItems.hpShieldDmg = "건강 +42%, 피해 -30%";
        DescriptionItems.agShieldDmg = "받는 모든 피해의 % 감소(데미지와 민첩성의 % 차이만큼)";
        DescriptionItems.dmgShieldDmg = "효과가 적용된 첫 번째 피해는 적에게 리디렉션됩니다. 데미지 20% 감소";

        DescriptionItems.hpHorseHp = "적중할 때마다 적의 최대 체력(잃어버린 체력의 15%)을 소모하고 받은 양의 70%(-70% 피해)를 회복합니다.";
        DescriptionItems.agHorseHp = "+42% 민첩성, -30% 건강";
        DescriptionItems.dmgHorseHp = "적중할 때마다 체력이 증가합니다(23% 피해).";
        DescriptionItems.hpHorseAg = "상대는 체력을 회복하는 대신 의도한 치유의 절반 피해를 입습니다.";
        DescriptionItems.agHorseAg = "말의 속도를 늦춘다";
        DescriptionItems.dmgHorseAg = "빗나갈 때마다 영웅의 피해가 24% 증가하고 적중 시 보너스가 재설정됩니다.";
        DescriptionItems.hpHorseDmg = "명중할 때마다 자신에게 피해(14% 피해)와 적(영웅 최대 체력의 7%)을 입힙니다.";
        DescriptionItems.agHorseDmg = "+42% 민첩성, -30% 피해";
        DescriptionItems.dmgHorseDmg = "충돌할 때마다 피해를 줍니다(적군 피해의 12%에서).";

        DescriptionItems.hpSpearHp = "민첩성 증가(잃어버린 체력의 6%만큼)";
        DescriptionItems.agSpearHp = "체력이 적을 때 민첩성이 증가합니다(민첩성 35% 증가).";
        DescriptionItems.dmgSpearHp = "피해량 +42%, 체력 -30%";
        DescriptionItems.hpSpearAg = "첫 번째 실패 후 적과 영웅을 치유합니다(영웅 최대 체력과 민첩성 차이의 30%에서)";
        DescriptionItems.agSpearAg = "체력 재생(적군 피해의 %만큼), 체력이 최대일 때 값이 1.5배 더 빠르게 증가합니다.";
        DescriptionItems.dmgSpearAg = "피해량 +42%, 민첩성 -30%";
        DescriptionItems.hpSpearDmg = "유닛의 피해를 줄이는 방어구를 부여합니다(현재 체력의 7%만큼).";
        DescriptionItems.agSpearDmg = "32초에 적의 체력은 영웅의 대미지 + 체력이 대미지보다 높으면 1과 같습니다.";
        DescriptionItems.dmgSpearDmg = "각각의 두 번째 충돌은 건너뜁니다.";
        DescriptionItems.HideButtonDes();
    }
    public void ChangeFontForLanguage(string a)
    {
        restart.font = (TMP_FontAsset)Resources.Load(a);
        returnText.font = (TMP_FontAsset)Resources.Load(a);
        goOn.font = (TMP_FontAsset)Resources.Load(a);
        goOn.font = (TMP_FontAsset)Resources.Load(a);
        goOut.font = (TMP_FontAsset)Resources.Load(a);
        other.font = (TMP_FontAsset)Resources.Load(a);
        characters.font = (TMP_FontAsset)Resources.Load(a);
        language.font = (TMP_FontAsset)Resources.Load(a);
        returnText.font = (TMP_FontAsset)Resources.Load(a);
        blockAd.font = (TMP_FontAsset)Resources.Load(a);
        sound.font = (TMP_FontAsset)Resources.Load(a);
        aboutGame.font = (TMP_FontAsset)Resources.Load(a);
        aboutGameText.font = (TMP_FontAsset)Resources.Load(a);
        aboutMe.font = (TMP_FontAsset)Resources.Load(a);
        aboutMeText.font = (TMP_FontAsset)Resources.Load(a);
        hero2.font = (TMP_FontAsset)Resources.Load(a);
        hero3.font = (TMP_FontAsset)Resources.Load(a);
        descriptionHpHero.font = (TMP_FontAsset)Resources.Load(a);
        descriptionHpEnemy.font = (TMP_FontAsset)Resources.Load(a);
        descriptionHpLvl.font = (TMP_FontAsset)Resources.Load(a);
        descriptionAgLvl.font = (TMP_FontAsset)Resources.Load(a);
        descriptionDmgLvl.font = (TMP_FontAsset)Resources.Load(a);


    }
}
