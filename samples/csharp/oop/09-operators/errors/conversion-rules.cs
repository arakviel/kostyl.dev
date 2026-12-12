// CS0557, CS0556, CS0555: обмеження на власні перетворення
class Grade
{
    public static implicit operator int(Grade grade) => 1;

    public static explicit operator int(Grade grade) => 1;

    public static implicit operator string(int value) => "";

    public static implicit operator Grade(Grade grade) => grade;
}
