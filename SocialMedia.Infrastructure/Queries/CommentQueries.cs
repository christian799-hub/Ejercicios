using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMedia.Infrastructure.Queries
{
    public static class CommentQueries
    {
        public static string Post3MesesAtrasMayores25 = @"
                        SELECT 
                        c.Id AS IdComment,
                        c.Description AS CommentDescription,
                        u.FirstName,
                        u.LastName,
                        TIMESTAMPDIFF(YEAR, u.DateOfBirth, CURDATE()) AS Edad
                    FROM 
                        Comment c
                    INNER JOIN 
                        User u ON c.UserId = u.Id
                    WHERE 
                        c.Date >= DATE_SUB(CURDATE(), INTERVAL 3 MONTH)
                        AND c.Date <= CURDATE()
                        AND TIMESTAMPDIFF(YEAR, u.DateOfBirth, CURDATE()) > 25
                    ORDER BY 
                        c.Date DESC;
        ";
    }
}


