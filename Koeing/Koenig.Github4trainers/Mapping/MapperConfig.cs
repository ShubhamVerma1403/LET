using AutoMapper;
using System;
using System.Linq;
using System.Reflection;

namespace Koenig.Github4trainers.Mapping
{
    internal static class MapperConfig
    {
        private static bool _mappingRegistered;

        internal static void RegisterMapping()
        {
            var profiles = GetProfiles();

            foreach (var profile in profiles)
            {
                Mapper.AddProfile(profile);
            }
        }

        internal static Profile[] GetProfiles()
        {
            var profileType = typeof(Profile);
            var profiles = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t =>
                        profileType.IsAssignableFrom(t)
                        && t.GetConstructor(Type.EmptyTypes) != null)
                .Select(Activator.CreateInstance)
                .Cast<Profile>()
                .ToArray();
            return profiles;
        }

        internal static void RegisterMappingIfNotRegistered()
        {
            if (!_mappingRegistered)
            {
                RegisterMapping();
                _mappingRegistered = true;
            }
        }
    }
}