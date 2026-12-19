using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.SQL
{
    public static class UserSQL
    {
        public static readonly string SELECT_USER_BY_ID_FOR_UPDATE = "SELECT * FROM users WHERE id = {0} FOR UPDATE";
    }
}
