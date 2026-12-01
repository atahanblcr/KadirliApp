using System.Reflection;
using FluentAssertions;
using KadirliApp.Api.Controllers;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.RateLimiting;
using Xunit;

namespace KadirliApp.Tests.Unit.Api;

/// <summary>
/// Play 🚀 0 / Y12 — <c>AuthController</c>'ın <b>her</b> aksiyonu bir hız sınırı politikasını AÇIKÇA taşır
/// ve kimlik denemesi uçları sıkı kovadadır (yapısal; kapsam yansımayla türer).
/// </summary>
/// <remarks>
/// Sınıf düzeyindeki tek politika kaldırıldı; artık unutulan bir öznitelik yeni bir auth ucunu yalnız global
/// 300/dk'ya bırakırdı — brute-force yüzeyi sessizce açılırdı. Bu test onu kırmızıya düşürür.
/// </remarks>
public class AuthRateLimitPolicyTests
{
    private static readonly string[] KnownPolicies = { "auth", "auth-signup", "auth-session" };

    private static IEnumerable<MethodInfo> Actions() =>
        typeof(AuthController).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any());

    private static string? PolicyOf(MethodInfo m) => m.GetCustomAttribute<EnableRateLimitingAttribute>()?.PolicyName;

    [Fact]
    public void EveryAuthAction_DeclaresAKnownPolicy()
    {
        Actions().Should().HaveCountGreaterThan(4, "tarama boşsa iddia vakum olur");

        foreach (var action in Actions())
            KnownPolicies.Should().Contain(PolicyOf(action), $"{action.Name} açık bir auth politikası taşımalı");
    }

    [Theory]
    [InlineData(nameof(AuthController.Login))]
    [InlineData(nameof(AuthController.VerifyOtp))]
    public void CredentialAttempts_StayInTheStrictBucket(string action)
        => PolicyOf(typeof(AuthController).GetMethod(action)!).Should().Be("auth");

    [Theory]
    [InlineData(nameof(AuthController.Refresh))]
    [InlineData(nameof(AuthController.Logout))]
    public void SessionMaintenance_IsNotInTheStrictBucket(string action)
        => PolicyOf(typeof(AuthController).GetMethod(action)!).Should().Be("auth-session");
}
