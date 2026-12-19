using System;
using System.Collections.Generic;
using System.Text;

namespace food.Infrastructure.Database.SQL
{
    public static class SpaceSQL
    {
        public static readonly string SELECT_BY_ID_FOR_UPDATE = "SELECT * FROM spaces WHERE id = {0} FOR UPDATE";
    }
}
