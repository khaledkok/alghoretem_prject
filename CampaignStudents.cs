// Â–« «·„·› «·«÷«›Ì ·«‰ „«⁄‰œÌ Õ÷Ê— 
using System;
class TreeStudent
{
    public int Id;
    public string Name;
    public double Average;
    public TreeStudent Left;
    public TreeStudent Right;
}

class CampaignStudents
{
    static TreeStudent root = null;

    public static void Insert(int id, string name, double avg)
    {
        InsertNode(ref root, id, name, avg);
    }

    static void InsertNode(ref TreeStudent node, int id, string name, double avg)
    {
        if (node == null)
        {
            node = new TreeStudent();
            node.Id = id;
            node.Name = name;
            node.Average = avg;
            return;
        }
        if (avg < node.Average)
            InsertNode(ref node.Left, id, name, avg);
        else
            InsertNode(ref node.Right, id, name, avg);
    }

    public static void ShowTopStudents()
    {
        ShowTop(root);
    }

    static void ShowTop(TreeStudent node)
    {
        if (node == null) return;
        ShowTop(node.Left);
        if (node.Average > 85)
            Console.WriteLine(node.Name + " - " + node.Average);
        ShowTop(node.Right);
    }
}