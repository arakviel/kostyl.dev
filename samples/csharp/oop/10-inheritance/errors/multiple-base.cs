// CS1721: у класу може бути лише один базовий клас
Assistant assistant = new Assistant();

class Student { }

class Teacher { }

class Assistant : Student, Teacher { }
