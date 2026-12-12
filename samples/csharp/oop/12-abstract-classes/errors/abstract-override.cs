// Після abstract override нащадок зобов'язаний написати власний метод
abstract class Entity
{
    public abstract override string ToString();
}

class Draft : Entity { }
