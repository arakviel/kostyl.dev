// sealed override забороняє перевизначати метод далі по ланцюжку
class Person
{
    public virtual string Role() => "людина";
}

class Student : Person
{
    public sealed override string Role() => "студент";
}

class GraduateStudent : Student
{
    public override string Role() => "аспірант";
}
