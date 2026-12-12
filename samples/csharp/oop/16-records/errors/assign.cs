// Властивості позиційного record class записуються лише під час створення
Track track = new Track("Дощ", "Полин", 215);
track.Seconds = 200;

record Track(string Title, string Artist, int Seconds);
