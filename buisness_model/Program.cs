// See https://aka.ms/new-console-template for more information

using BuisnessModel.model;

Teacher t = new Teacher("a",new TeacherIdentifier("asdad"));
Teacher t2 = new Teacher("a",new TeacherIdentifier("asdad"));
Console.WriteLine(t.Equals(t2));
