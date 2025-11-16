using System;

namespace Formulatrix.Repository
{
    public class RepositoryNotInitializedException : Exception
    {
        public RepositoryNotInitializedException() : base("Repository has not been initialized.") { }
    }
}
