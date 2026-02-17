using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Koenig.AppService.Dto.Mappers
{
    internal static class MapperConfig
    {
        private static bool mappingRegistered = false;
        internal static void RegisterMapping()
        {
            var profiles = GetProfiles();

            foreach (var profile in profiles)
            {
                Mapper.AddProfile(profile);
            }
        }
        internal static IEnumerable<Profile> GetProfiles()
        {
            var profileType = typeof(Profile);
            var profiles = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => profileType.IsAssignableFrom(t)
                    && t.GetConstructor(Type.EmptyTypes) != null)
                .Select(Activator.CreateInstance)
                .Cast<Profile>();
            return profiles;
        }
        internal static void RegisterMappingIfNotRegistered()
        {
            if (!mappingRegistered)
            {
                RegisterMapping();
                mappingRegistered = true;
            }
        }
    }
}
