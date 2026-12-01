namespace c_basics_session05
{
    internal class Program
    {
        public enum Genre { Fiction, NonFiction, Science }
        class Book
        {
            private string password {  get; set; }
            internal int copiesInStock { get; set; }
            public string Title {  get; set; }
            public Genre genre { get; set; }

        }
        static void Main(string[] args)
        {
            #region Q01
            //Book bk = new Book();
            //bk.password
            //give me error
            //passord feild doesn't accessible ..
            //due to its access modifier private => you can't access it outside the class. 
            #endregion

            #region Q02
            Book bk = new Book();
            bk.copiesInStock = 13;
            //yes , it compiles because the class and the main inside the same assembly. 
            #endregion

            #region Q03
            //bk.Title = "Test";
            //Console.WriteLine(bk.Title); 
            #endregion

            #region Q04
            bk.genre = Genre.Science;
            //Console.WriteLine(bk.genre);
            #endregion

            #region Q05
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region Q06
            //int genreNumber = 1;
            //Console.WriteLine((Enum.IsDefined(typeof(Genre), genreNumber)) ?
            //    (Genre)genreNumber : "not found");
            #endregion

            #region Q07
            Genre gr = new Genre();
            gr = Genre.Fiction;
            string grText = gr.ToString();
            Console.WriteLine(grText); 
            #endregion

            #region Q08
            //string genreText = "Science";
            //Genre genre = Enum.Parse<Genre>(genreText);
            //Console.WriteLine(genre);
            #endregion

            #region Q09
            Genre genre = new Genre();
            string genreText = "Mystery";
            bool b = Enum.TryParse(genreText, out genre);

            if (b)
            {
                Console.WriteLine(genre);
            }
            else
            {
                Console.WriteLine("unknown genre");
            }

            #endregion
        }
    }
}
