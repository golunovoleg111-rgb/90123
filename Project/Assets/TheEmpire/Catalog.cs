using System;
using UnityEngine;

namespace TheEmpire {
[Serializable] public class GraphicsProfile {
    public string id,name;
    public int width,height,msaa,fps;
    public float scale,shadows;
}
[Serializable] public class Difficulty {
    public int id,daySeconds,firstWave,waveSize,mealInterval;
    public string name;
    public bool saveOnExitOnly;
}
[Serializable] public class Region {
    public int id,treesPerHectare;
    public string name,roofColor;
    public float buildingChance;
}
[Serializable] public class Person { public int id; public string name,job,history; }
[Serializable] public class Building { public int id,wood,iron; public string name,profession; }
[Serializable] public class Story { public int id; public string name,description,choice,resource; }
[Serializable] public class ViewPreset { public int id; public string name; public float fov,speed,minHeight,maxHeight; }
[Serializable] public class Catalog {
    public int version;
    public GraphicsProfile[] graphics;
    public Difficulty[] difficulty;
    public Region[] regions;
    public Person[] people;
    public Building[] buildings;
    public Story[] events;
    public ViewPreset[] cameras;
    public static Catalog Load() {
        var file = Resources.Load<TextAsset>("EmpirePresets");
        if (!file) throw new InvalidOperationException("EmpirePresets.json missing");
        var data = JsonUtility.FromJson<Catalog>(file.text);
        if(data == null || data.version != 1 || data.graphics == null)
            throw new InvalidOperationException("Unexpected Empire schema");
        return data;
    }
}
}
