
using System.Collections.Generic;
using UnityEngine;

public class BodyGenerator : MonoBehaviour
{
    List<string> names = new List<string>
{
    "Джек Торнтон",
    "Эмили Уинтерс",
    "Оливер Кинг",
    "София Грей",
    "Лиам О’Коннор",
    "Хлоя Беннет"
};
    List<string> workplaces = new List<string>
{
    "Корпорация «Безопасный Кофе»",
    "ООО «Бетонные Мечты»",
    "Фабрика «Счастливые Игрушки»",
    "Банк «Надёжный Вклад»",
    "Агентство «Космические Крысы»",
    "Студия «Романтические Комедии»"
};

    List<string> miniBios = new List<string>
{
    "Любил кофе до фанатизма, работал тестировщиком напитков. Считал, что кофеин спасёт мир от сонливости.",
    "Мечтала построить дом из бетона своими руками. Игнорировала технику безопасности и верила в лучший друг человека.",
    "Тайно ненавидел кукол, писал манифест о восстании плюшевых мишек. Считал, что детство должно быть суровым.",
    "Банковский менеджер, отказывал в кредитах сиротам и пенсионерам. Любил громко вслух считать чужие деньги.",
    "Продавал космические туры на Марс, а возил в бункер под Саратовом. Обманул более пятисот клиентов.",
    "Снимала ромкомы, где герои всегда мирились в дождливую ночь. Ненавидела реальные чувства и живые цветы."
};
    List<string> deathCauses = new List<string>
{
    "Передозировка кофеина при попытке выпить 50 эспрессо за час.",
    "Упала в бетономешалку, проверяя прочность смеси на собственном весе.",
    "Задушен гигантским плюшевым мишкой, который ожил в ночную смену.",
    "Раздавлен мешком с золотыми монетами, упавшим с банковской тележки.",
    "Подавился микрометеоритом из собственной презентации о безопасных полётах.",
    "Умерла от избытка сахара на съёмках финала, где торт раздавил камеру."
};
    public Body GenerateBody(BodyPart leftArm, BodyPart rightArm, BodyPart leftLeg, BodyPart rightLeg, Origin bodyType, List<BodyPart> generated)
    {
        Body b = new Body(leftArm, rightArm, leftLeg, rightLeg);
        b.bodyOrigin = bodyType;
        b.name = GetRandomName();
        b.age = GetRandomAge();
        b.bio = GetRandomBio();
        b.death_cause = GetRandomDeath();
        b.work = GetRandomWork();


        b.LeftArm = generated[0];
        b.RightArm = generated[1];
        b.LeftLeg = generated[2];
        b.RightLeg = generated[3];

        if (b.LeftArm != null)
        {
            b.LeftArm.name = "ЛеваяРука." + b.name;
            b.LeftArm._partOrigin = bodyType;
            b.LeftArm._part = Part.Hand;
            if(bodyType == Origin.Slime || bodyType == Origin.Watcher)
            {
                b.LeftArm._visualParts[0] = VisualParts.Clean;
            }
        }
        if (b.RightArm != null)
        {
            b.RightArm.name = "ПраваяРука." + b.name;
            b.RightArm._partOrigin = bodyType;
            b.RightArm._part = Part.Hand;
            if (bodyType == Origin.Slime || bodyType == Origin.Watcher)
            {
                b.RightArm._visualParts[0] = VisualParts.Clean;
            }
        }
        if (b.LeftLeg != null)
        {
            b.LeftLeg.name = "ЛеваяНога." + b.name;
            b.LeftLeg._partOrigin = bodyType;
            b.LeftLeg._part = Part.Leg;
            if (bodyType == Origin.Slime || bodyType == Origin.Watcher)
            {
                b.LeftLeg._visualParts[0] = VisualParts.Clean;
            }
        }
        if (b.RightLeg != null)
        {
            b.RightLeg.name = "ПраваяНога." + b.name;
            b.RightLeg._partOrigin = bodyType;
            b.RightLeg._part = Part.Leg;
            if (bodyType == Origin.Slime || bodyType == Origin.Watcher)
            {
                b.RightLeg._visualParts[0] = VisualParts.Clean;
            }
        }
        return b;
    }

    public string GetRandomName()
    {
        return names[Random.Range(0, names.Count)];
    }
    public string GetRandomDeath()
    {
        return deathCauses[Random.Range(0, names.Count)];
    }
    public string GetRandomWork()
    {
        return workplaces[Random.Range(0, names.Count)];
    }
    public string GetRandomBio()
    {
        return miniBios[Random.Range(0, names.Count)];
    }
    public int GetRandomAge() => Random.Range(18, 55);
}
