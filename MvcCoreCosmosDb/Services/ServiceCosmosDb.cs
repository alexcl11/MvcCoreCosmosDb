using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Azure.Cosmos;
using MvcCoreCosmosDb.Models;

namespace MvcCoreCosmosDb.Services
{
    public class ServiceCosmosDb
    {
        // DENTRO DE COSMOS SE TRABAJA CON LOS CONTAINERS
        // QUE ES DONDE ESTAN LOS ITEMS
        // EN NUESTRO EJEMPLO TAMBIEN VAMOS A CREAR EL CONTAINER
        // POR LO QUE RECIBIREMOS EL COSMOS CLIENT

        private CosmosClient cosmosClient;
        private Container cosmosContainer;

        public ServiceCosmosDb(CosmosClient cosmosClient, Container container)
        {
            this.cosmosClient = cosmosClient;
            this.cosmosContainer = container;
        }

        // VAMOS A CREAR UN METODO PARA LA BASE DE DATOS Y EL CONTENEDOR DE COSMOS DB EN CELESTE
        public async Task CreateDatabaseAsync()
        {
            await this.cosmosClient.CreateDatabaseIfNotExistsAsync("vehiculoscosmos");
            // CREAMOS UN CONTENEDOR PARA LA BBDD
            ContainerProperties properties = new ContainerProperties("containercoches", "/id");
            await this.cosmosClient.GetDatabase("vehiculoscosmos").CreateContainerIfNotExistsAsync(properties);
        }

        public async Task CreateCocheAsync(Coche coche)
        {
            // CUANDO INSERTAMOS DEBEMOS INDICAR DE FORMA EXPLICITA EL DATO PARA EL PARTITION KEY
            await this.cosmosContainer.CreateItemAsync<Coche>(coche, new PartitionKey(coche.Id));
        }

        // RECUPERAR TODOS LOS DATOS
        public async Task<List<Coche>> GetCochesAsync()
        {
            // NO SQL NUNCA SABE LOS REGISTROS TOTALES, NO FUNCIONA ASI
            // DEBEMOS RECORRER CON UN WHILE PARA EXTRAER LOS REGISTROS
            var query = this.cosmosContainer.GetItemQueryIterator<Coche>();
            List<Coche> coches = new List<Coche>();
            while (query.HasMoreResults)
            {
                var results = await query.ReadNextAsync();
                // POR CADA RESULTADO AGREGAMOS A LA COLECCION
                // AUNQUE SOLO SEA COCHE A COCHE, DEVUELVE COMO SI FUERAN VARIOS COCHES
                coches.AddRange(results);
            }
            return coches;
        }

        // BUSCAR COCHES, PARA BUSCAR SE HACE POR SU ID Y SU PARTITION KEY
        public async Task<Coche> FindCocheAsync(string id)
        {
            ItemResponse<Coche> response = await this.cosmosContainer.ReadItemAsync<Coche>(id, new PartitionKey(id));
            return response.Resource;
        }

        public async Task DeleteCocheAsync(string id)
        {
            await this.cosmosContainer.DeleteItemAsync<Coche>(id, new PartitionKey(id));
        }

        public async Task UpdateCocheAsync(Coche coche)
        {
            // EXISTE UN METODO LLAMADO UPSERT Y QUE SI LO ENCUENTRA LO MODIFICA Y SINO LO CREA
            await this.cosmosContainer.UpsertItemAsync<Coche>(coche, new PartitionKey(coche.Id));
        }

        public async Task<List<Coche>> GetCochesMarcaAsync(string marca) 
        {
            string sql = "SELECT * FROM c WHERE c.Marca = '" + marca + "'";
            QueryDefinition definition = new QueryDefinition(sql);
            var query = this.cosmosContainer.GetItemQueryIterator<Coche>(definition);
            List<Coche> coches = new List<Coche>();
            while (query.HasMoreResults)
            {
                var results = await query.ReadNextAsync();
                coches.AddRange(results);
            }
            return coches;
        }
    }
}
