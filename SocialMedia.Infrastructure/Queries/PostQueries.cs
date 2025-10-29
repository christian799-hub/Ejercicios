using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Infrastructure.Queries
{
    public static class PostQueries
    {
        public static string PostQuerySqlServer = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        OFFSET 0 ROWS FETCH NEXT @Limit ROWS ONLY;";
        public static string PostQueryMySQl = @"
                        select Id, UserId, Date, Description, Imagen 
                        from post 
                        order by Date desc
                        LIMIT @Limit
                    ";
        public static string PostComentadosUsuariosActivos = @"
                        SELECT 
                        p.Id AS PostId,
                        p.Description,
                        COUNT(c.Id) AS TotalComentarios
                    FROM Post p
                    JOIN Comment c ON p.Id = c.PostId
                    JOIN User u ON c.UserId = u.Id
                    WHERE u.IsActive = 1        
                    GROUP BY p.Id, p.Description
                    HAVING COUNT(c.Id) > 2
                    ORDER BY TotalComentarios DESC;            
                    ";

        public static string Post3ComentariosUsuarioDiferentes = @"
                       SELECT 
                       u.FirstName,
                       u.LastName,
                       COUNT(DISTINCT p.UserId) AS CantidadUsuariosDiferentes
                    FROM User u
                    INNER JOIN 
                        `Comment` c ON u.Id = c.UserId
                    INNER JOIN 
                        `Post` p ON c.PostId = p.Id
                    GROUP BY 
                        u.Id, u.FirstName, u.LastName
                    HAVING 
                        COUNT(DISTINCT p.UserId) >= 3
                    ORDER BY 
                        CantidadUsuariosDiferentes DESC;          
                    ";

        public static string PostComentariosUsuariosMenores = @"
                        SELECT 
                        p.Id AS IdPost,
                        p.Description AS PostDescription,
                        COUNT(c.Id) AS CantidadComentariosMenores
                    FROM 
                        Post p
                    INNER JOIN 
                        Comment c ON p.Id = c.PostId
                    INNER JOIN 
                        User u ON c.UserId = u.Id
                    WHERE 
                        TIMESTAMPDIFF(YEAR, u.DateOfBirth, CURDATE()) < 18
                    GROUP BY 
                        p.Id, p.Description
                    HAVING 
                        COUNT(c.Id) > 0
                    ORDER BY 
                        CantidadComentariosMenores DESC;";

        public static string PostsSinComentariosActivos = @"
                        SELECT 
                        p.Id AS IdPost,
                        p.Description AS PostDescription,
                        p.Date AS PostDate
                    FROM 
                        Post p
                    LEFT JOIN 
                        Comment c ON p.Id = c.PostId AND c.IsActive = 1
                    LEFT JOIN 
                        User u ON c.UserId = u.Id AND u.IsActive = 1
                    WHERE 
                        c.Id IS NULL
                    ORDER BY 
                        p.Date DESC;";


    }
}
