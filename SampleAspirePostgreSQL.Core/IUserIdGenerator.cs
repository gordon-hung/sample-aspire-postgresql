using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleAspirePostgreSQL.Core;
public interface IUserIdGenerator
{
	string NewId();
}
