// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'social_login_result.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

_SocialLoginResult _$SocialLoginResultFromJson(Map<String, dynamic> json) =>
    _SocialLoginResult(
      isNewUser: json['isNewUser'] as bool? ?? false,
      socialToken: json['socialToken'] as String?,
      prefill: json['prefill'] == null
          ? null
          : SocialPrefill.fromJson(json['prefill'] as Map<String, dynamic>),
      accessToken: json['accessToken'] as String?,
      refreshToken: json['refreshToken'] as String?,
      expiresIn: (json['expiresIn'] as num?)?.toInt(),
    );

Map<String, dynamic> _$SocialLoginResultToJson(_SocialLoginResult instance) =>
    <String, dynamic>{
      'isNewUser': instance.isNewUser,
      'socialToken': instance.socialToken,
      'prefill': instance.prefill,
      'accessToken': instance.accessToken,
      'refreshToken': instance.refreshToken,
      'expiresIn': instance.expiresIn,
    };

_SocialPrefill _$SocialPrefillFromJson(Map<String, dynamic> json) =>
    _SocialPrefill(
      provider: json['provider'] as String?,
      email: json['email'] as String?,
      displayName: json['displayName'] as String?,
    );

Map<String, dynamic> _$SocialPrefillToJson(_SocialPrefill instance) =>
    <String, dynamic>{
      'provider': instance.provider,
      'email': instance.email,
      'displayName': instance.displayName,
    };
