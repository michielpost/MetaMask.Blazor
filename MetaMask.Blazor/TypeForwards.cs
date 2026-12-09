using System.Runtime.CompilerServices;
using MetaMask.Blazor;
using MetaMask.Blazor.Enums;
using MetaMask.Blazor.Exceptions;
using MetaMask.Blazor.Extensions;

[assembly: TypeForwardedTo(typeof(IMetaMaskService))]
[assembly: TypeForwardedTo(typeof(MetaMaskService))]
[assembly: TypeForwardedTo(typeof(ServiceCollectionExtensions))]
[assembly: TypeForwardedTo(typeof(Chain))]
[assembly: TypeForwardedTo(typeof(NoMetaMaskException))]
[assembly: TypeForwardedTo(typeof(UserDeniedException))]
[assembly: TypeForwardedTo(typeof(HexExtensions))]
