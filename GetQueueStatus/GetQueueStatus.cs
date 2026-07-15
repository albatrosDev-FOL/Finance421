using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetQueueStatus
{
   
    public class GetQueueStatus
    {
        public Integra_Base.Integra_Base.GetQueueStatus Inactive;
        public async void Start()
        {
            Inactive = new Integra_Base.Integra_Base.GetQueueStatus();
            try
            {
                await Task.Run(() =>
                {
                    int progress = 0;
                    for (;;)
                    {
                        Inactive.Inactividad(10);
                    }
                });
            }
            catch (Exception ex)
            {

            }
        }
    }
}
