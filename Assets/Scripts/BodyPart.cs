
using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEditor;
using UnityEngine;
[System.Serializable]
public class BodyPart
{
    public Rarity _partRarity;

    public Origin _partOrigin;

    public List<VisualParts> _visualParts = new();

    public Part _part;

    public string name;

    public override string ToString()
    {
        return name + _partOrigin.ToDescriptionString();
    }
    public BodyPart()
    {
        name = "DefaultName";
        _part = Part.Leg;
        _partOrigin = Origin.Human;
        _visualParts = new();
        _partRarity = Rarity.Fresh;

    }

    public BodyPart(Rarity r, Origin o, Part p, List<VisualParts> vp)
    {
        name = "DefaultName";
        _partOrigin = o;
        _partRarity = r;
        _part = p;
        _visualParts = vp;
    }

    public BodyPart(Rarity r, Origin o, Part p, VisualParts vp)
    {
        _partOrigin = o;
        _partRarity = r;
        _part = p;
        _visualParts = new List<VisualParts> { vp };
    }

    public override bool Equals(object obj)
    {
        BodyPart o = (BodyPart)obj;
        return _part == o._part && _partRarity == o._partRarity && _partOrigin == o._partOrigin;
    }
}

public enum Part
{
    [Description("Нога")]
    Leg,
    [Description("Рука")]
    Hand,
    [Description("Любая")]
    Any
}

public enum Rarity
{
    [Description("Свежее")]
    Fresh,
    [Description("Подгнивающее")]
    Bad,
    [Description("Некротинка")]
    Necro,
    [Description("Любая")]
    Any
}

public enum Origin
{
    [Description("Человеческое")]
    Human,
    [Description("Вампирическое")]
    Vampo,
    [Description("Рыбное")]
    Fish,
    [Description("Слизневое")]
    Slime,
    [Description("Смотрительное")]
    Watcher
}

public enum VisualParts
{
    [Description("Отсутствуют")]
    Clean,
    [Description("Пирсинг")]
    Piercing,
    [Description("Тату")]
    Tatoo,
    [Description("Любая")]
    Any,
    [Description("Никакая")]
    None

}

[System.Serializable]
public class Body
{
    public Origin bodyOrigin;
    public BodyPart LeftArm, RightArm, LeftLeg, RightLeg;
    public List<BodyPart> parts = new();
    public string name;
    public int age;
    public string work;
    public string bio;
    public string death_cause;

    public Body(BodyPart leftArm, BodyPart rightArm, BodyPart leftLeg, BodyPart rightLeg)
    {
        if (leftArm != null)
        {
            parts.Add(leftArm);
            leftArm._part = Part.Hand;
        }
        if (rightArm != null)
        {

            parts.Add(rightArm);
            rightArm._part = Part.Hand;
        }
        if (leftLeg != null)
        {
            parts.Add(leftLeg);
            leftLeg._part = Part.Leg;
        }
        if (rightLeg != null)
        {
            parts.Add(rightLeg);
            rightLeg._part = Part.Leg;
        }

        LeftArm = leftArm;
        RightArm = rightArm;
        LeftLeg = leftLeg;
        RightLeg = rightLeg;


    }
}
public static class MyEnumExtensions
{
    public static string ToDescriptionString(this Part val)
    {
        DescriptionAttribute[] attributes = (DescriptionAttribute[])val
           .GetType()
           .GetField(val.ToString())
           .GetCustomAttributes(typeof(DescriptionAttribute), false);
        return attributes.Length > 0 ? attributes[0].Description : string.Empty;
    }
    public static string ToDescriptionString(this Rarity val)
    {
        DescriptionAttribute[] attributes = (DescriptionAttribute[])val
           .GetType()
           .GetField(val.ToString())
           .GetCustomAttributes(typeof(DescriptionAttribute), false);
        return attributes.Length > 0 ? attributes[0].Description : string.Empty;
    }
    public static string ToDescriptionString(this Origin val)
    {
        DescriptionAttribute[] attributes = (DescriptionAttribute[])val
           .GetType()
           .GetField(val.ToString())
           .GetCustomAttributes(typeof(DescriptionAttribute), false);
        return attributes.Length > 0 ? attributes[0].Description : string.Empty;
    }
    public static string ToDescriptionString(this VisualParts val)
    {
        DescriptionAttribute[] attributes = (DescriptionAttribute[])val
           .GetType()
           .GetField(val.ToString())
           .GetCustomAttributes(typeof(DescriptionAttribute), false);
        return attributes.Length > 0 ? attributes[0].Description : string.Empty;
    }
}