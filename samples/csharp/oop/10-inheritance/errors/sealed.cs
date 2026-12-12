// CS0509: від sealed-класу не наслідують
Report report = new Report();

sealed class Invoice { }

class Report : Invoice { }

class Text : string { }
