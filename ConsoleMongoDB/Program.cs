using MongoDB.Driver;

var client = new MongoClient("mongodb+srv://fesperli_db_user:hj2GKIspaYMD9yvM@interacaomongo.h12szi5.mongodb.net/");

var database = client.GetDatabase("interacaoMongoDb"); //use nomedobanco

var collection = database.GetCollection<User>("Usuarios");

//var usuario = new User("Felipe", "123@mudar");

//collection.InsertOne(usuario);

//var usuarioNovos = new List<User>();
//for (int i = 0; i < 10; i++)
//{
//    usuarioNovos.Add(new User("Maria", "123@mudar"));
//    usuarioNovos.Add(new User("Joao", "123@mudar"));
//    usuarioNovos.Add(new User("Gabriel", "123@mudar"));
//}

//collection.InsertMany(usuarioNovos);

//usuarioNovos.Add(new User("Maria", "123@mudar"));
//usuarioNovos.Add(new User("Joao", "123@mudar"));
//usuarioNovos.Add(new User("Gabriel", "123@mudar"));

//collection.InsertMany(usuarioNovos);

//var usuarios = collection.Find(_ => true).ToList();

//var usuarioNovos = await collection.FindAsync(x => x.IsActive == true).Result.ToListAsync();

foreach (var user in await collection.FindAsync(x => x.IsActive == true).Result.ToListAsync())
{
    Console.WriteLine(user);
    Console.WriteLine("======");
}
Console.WriteLine("aq continua minha aplicacao");
//foreach (var user in usuarios)
//{
//    Console.WriteLine(user);
//    Console.WriteLine("-----------------");
//}

//var usuario = collection.Find(x => x.Id == "69172be26455121489d6b284").FirstOrDefault();
//var usuario = collection.Find(x => x.Password == "123@mudar").ToList(); 

//Console.WriteLine("Chegou do banco assim:" + usuario);
//Console.WriteLine(usuario.Count); (para lista)
//
//collection.ReplaceOne(x => x.Id == usuario.Id, usuario); //envia para o banco/aplicacao

//
//collection.UpdateOne<User>(x => x.Id == "69172be26455121489d6b284", )

collection.UpdateOne(
    x => x.Id == "69172be26455121489d6b284",
    Builders<User>.Update.Set(x => x.Login, "Felipe Dragao Guerreiro")
    );
   
//

//Console.WriteLine(collection.Find(x => x.Id == "69172be26455121489d6b284").FirstOrDefault());


//collection.DeleteOne(x => x.Id == "6917393ad92c5975c8f8d84f");  