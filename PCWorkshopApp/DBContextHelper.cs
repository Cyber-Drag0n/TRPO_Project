using System;

namespace PCWorkshopApp
{
    public partial class PCWorkshopDBEntities
    {
        private static PCWorkshopDBEntities _context;

        public static PCWorkshopDBEntities GetContext()
        {
            if (_context == null)
            {
                _context = new PCWorkshopDBEntities();
                _context.Configuration.ProxyCreationEnabled = true;
            }

            return _context;
        }
    }
}
