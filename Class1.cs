using System;


public interface IName
{
	public string GetNumber();

}
public abstract class Person
{
	public abstract string GetName();
}
public class Student : Person ,IName
{ 
	public override string GetName()
	{
		return "Student";
	}
	public string GetNumber()
	{
		return "090909090909";
    }
}




































