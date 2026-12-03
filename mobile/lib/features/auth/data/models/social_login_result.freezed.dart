// GENERATED CODE - DO NOT MODIFY BY HAND
// coverage:ignore-file
// ignore_for_file: type=lint
// ignore_for_file: unused_element, deprecated_member_use, deprecated_member_use_from_same_package, use_function_type_syntax_for_parameters, unnecessary_const, avoid_init_to_null, invalid_override_different_default_values_named, prefer_expression_function_bodies, annotate_overrides, invalid_annotation_target, unnecessary_question_mark

part of 'social_login_result.dart';

// **************************************************************************
// FreezedGenerator
// **************************************************************************

// dart format off
T _$identity<T>(T value) => value;

/// @nodoc
mixin _$SocialLoginResult {

 bool get isNewUser;/// Yalnız yeni kullanıcıda: kayıt jetonu. **Saklanmaz** — kayıt ekranı
/// bitene kadar bellekte taşınır (tempToken'ın kuralı).
 String? get socialToken; SocialPrefill? get prefill; String? get accessToken; String? get refreshToken; int? get expiresIn;
/// Create a copy of SocialLoginResult
/// with the given fields replaced by the non-null parameter values.
@JsonKey(includeFromJson: false, includeToJson: false)
@pragma('vm:prefer-inline')
$SocialLoginResultCopyWith<SocialLoginResult> get copyWith => _$SocialLoginResultCopyWithImpl<SocialLoginResult>(this as SocialLoginResult, _$identity);

  /// Serializes this SocialLoginResult to a JSON map.
  Map<String, dynamic> toJson();


@override
bool operator ==(Object other) {
  return identical(this, other) || (other.runtimeType == runtimeType&&other is SocialLoginResult&&(identical(other.isNewUser, isNewUser) || other.isNewUser == isNewUser)&&(identical(other.socialToken, socialToken) || other.socialToken == socialToken)&&(identical(other.prefill, prefill) || other.prefill == prefill)&&(identical(other.accessToken, accessToken) || other.accessToken == accessToken)&&(identical(other.refreshToken, refreshToken) || other.refreshToken == refreshToken)&&(identical(other.expiresIn, expiresIn) || other.expiresIn == expiresIn));
}

@JsonKey(includeFromJson: false, includeToJson: false)
@override
int get hashCode => Object.hash(runtimeType,isNewUser,socialToken,prefill,accessToken,refreshToken,expiresIn);

@override
String toString() {
  return 'SocialLoginResult(isNewUser: $isNewUser, socialToken: $socialToken, prefill: $prefill, accessToken: $accessToken, refreshToken: $refreshToken, expiresIn: $expiresIn)';
}


}

/// @nodoc
abstract mixin class $SocialLoginResultCopyWith<$Res>  {
  factory $SocialLoginResultCopyWith(SocialLoginResult value, $Res Function(SocialLoginResult) _then) = _$SocialLoginResultCopyWithImpl;
@useResult
$Res call({
 bool isNewUser, String? socialToken, SocialPrefill? prefill, String? accessToken, String? refreshToken, int? expiresIn
});


$SocialPrefillCopyWith<$Res>? get prefill;

}
/// @nodoc
class _$SocialLoginResultCopyWithImpl<$Res>
    implements $SocialLoginResultCopyWith<$Res> {
  _$SocialLoginResultCopyWithImpl(this._self, this._then);

  final SocialLoginResult _self;
  final $Res Function(SocialLoginResult) _then;

/// Create a copy of SocialLoginResult
/// with the given fields replaced by the non-null parameter values.
@pragma('vm:prefer-inline') @override $Res call({Object? isNewUser = null,Object? socialToken = freezed,Object? prefill = freezed,Object? accessToken = freezed,Object? refreshToken = freezed,Object? expiresIn = freezed,}) {
  return _then(_self.copyWith(
isNewUser: null == isNewUser ? _self.isNewUser : isNewUser // ignore: cast_nullable_to_non_nullable
as bool,socialToken: freezed == socialToken ? _self.socialToken : socialToken // ignore: cast_nullable_to_non_nullable
as String?,prefill: freezed == prefill ? _self.prefill : prefill // ignore: cast_nullable_to_non_nullable
as SocialPrefill?,accessToken: freezed == accessToken ? _self.accessToken : accessToken // ignore: cast_nullable_to_non_nullable
as String?,refreshToken: freezed == refreshToken ? _self.refreshToken : refreshToken // ignore: cast_nullable_to_non_nullable
as String?,expiresIn: freezed == expiresIn ? _self.expiresIn : expiresIn // ignore: cast_nullable_to_non_nullable
as int?,
  ));
}
/// Create a copy of SocialLoginResult
/// with the given fields replaced by the non-null parameter values.
@override
@pragma('vm:prefer-inline')
$SocialPrefillCopyWith<$Res>? get prefill {
    if (_self.prefill == null) {
    return null;
  }

  return $SocialPrefillCopyWith<$Res>(_self.prefill!, (value) {
    return _then(_self.copyWith(prefill: value));
  });
}
}


/// Adds pattern-matching-related methods to [SocialLoginResult].
extension SocialLoginResultPatterns on SocialLoginResult {
/// A variant of `map` that fallback to returning `orElse`.
///
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case final Subclass value:
///     return ...;
///   case _:
///     return orElse();
/// }
/// ```

@optionalTypeArgs TResult maybeMap<TResult extends Object?>(TResult Function( _SocialLoginResult value)?  $default,{required TResult orElse(),}){
final _that = this;
switch (_that) {
case _SocialLoginResult() when $default != null:
return $default(_that);case _:
  return orElse();

}
}
/// A `switch`-like method, using callbacks.
///
/// Callbacks receives the raw object, upcasted.
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case final Subclass value:
///     return ...;
///   case final Subclass2 value:
///     return ...;
/// }
/// ```

@optionalTypeArgs TResult map<TResult extends Object?>(TResult Function( _SocialLoginResult value)  $default,){
final _that = this;
switch (_that) {
case _SocialLoginResult():
return $default(_that);case _:
  throw StateError('Unexpected subclass');

}
}
/// A variant of `map` that fallback to returning `null`.
///
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case final Subclass value:
///     return ...;
///   case _:
///     return null;
/// }
/// ```

@optionalTypeArgs TResult? mapOrNull<TResult extends Object?>(TResult? Function( _SocialLoginResult value)?  $default,){
final _that = this;
switch (_that) {
case _SocialLoginResult() when $default != null:
return $default(_that);case _:
  return null;

}
}
/// A variant of `when` that fallback to an `orElse` callback.
///
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case Subclass(:final field):
///     return ...;
///   case _:
///     return orElse();
/// }
/// ```

@optionalTypeArgs TResult maybeWhen<TResult extends Object?>(TResult Function( bool isNewUser,  String? socialToken,  SocialPrefill? prefill,  String? accessToken,  String? refreshToken,  int? expiresIn)?  $default,{required TResult orElse(),}) {final _that = this;
switch (_that) {
case _SocialLoginResult() when $default != null:
return $default(_that.isNewUser,_that.socialToken,_that.prefill,_that.accessToken,_that.refreshToken,_that.expiresIn);case _:
  return orElse();

}
}
/// A `switch`-like method, using callbacks.
///
/// As opposed to `map`, this offers destructuring.
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case Subclass(:final field):
///     return ...;
///   case Subclass2(:final field2):
///     return ...;
/// }
/// ```

@optionalTypeArgs TResult when<TResult extends Object?>(TResult Function( bool isNewUser,  String? socialToken,  SocialPrefill? prefill,  String? accessToken,  String? refreshToken,  int? expiresIn)  $default,) {final _that = this;
switch (_that) {
case _SocialLoginResult():
return $default(_that.isNewUser,_that.socialToken,_that.prefill,_that.accessToken,_that.refreshToken,_that.expiresIn);case _:
  throw StateError('Unexpected subclass');

}
}
/// A variant of `when` that fallback to returning `null`
///
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case Subclass(:final field):
///     return ...;
///   case _:
///     return null;
/// }
/// ```

@optionalTypeArgs TResult? whenOrNull<TResult extends Object?>(TResult? Function( bool isNewUser,  String? socialToken,  SocialPrefill? prefill,  String? accessToken,  String? refreshToken,  int? expiresIn)?  $default,) {final _that = this;
switch (_that) {
case _SocialLoginResult() when $default != null:
return $default(_that.isNewUser,_that.socialToken,_that.prefill,_that.accessToken,_that.refreshToken,_that.expiresIn);case _:
  return null;

}
}

}

/// @nodoc
@JsonSerializable()

class _SocialLoginResult extends SocialLoginResult {
  const _SocialLoginResult({this.isNewUser = false, this.socialToken, this.prefill, this.accessToken, this.refreshToken, this.expiresIn}): super._();
  factory _SocialLoginResult.fromJson(Map<String, dynamic> json) => _$SocialLoginResultFromJson(json);

@override@JsonKey() final  bool isNewUser;
/// Yalnız yeni kullanıcıda: kayıt jetonu. **Saklanmaz** — kayıt ekranı
/// bitene kadar bellekte taşınır (tempToken'ın kuralı).
@override final  String? socialToken;
@override final  SocialPrefill? prefill;
@override final  String? accessToken;
@override final  String? refreshToken;
@override final  int? expiresIn;

/// Create a copy of SocialLoginResult
/// with the given fields replaced by the non-null parameter values.
@override @JsonKey(includeFromJson: false, includeToJson: false)
@pragma('vm:prefer-inline')
_$SocialLoginResultCopyWith<_SocialLoginResult> get copyWith => __$SocialLoginResultCopyWithImpl<_SocialLoginResult>(this, _$identity);

@override
Map<String, dynamic> toJson() {
  return _$SocialLoginResultToJson(this, );
}

@override
bool operator ==(Object other) {
  return identical(this, other) || (other.runtimeType == runtimeType&&other is _SocialLoginResult&&(identical(other.isNewUser, isNewUser) || other.isNewUser == isNewUser)&&(identical(other.socialToken, socialToken) || other.socialToken == socialToken)&&(identical(other.prefill, prefill) || other.prefill == prefill)&&(identical(other.accessToken, accessToken) || other.accessToken == accessToken)&&(identical(other.refreshToken, refreshToken) || other.refreshToken == refreshToken)&&(identical(other.expiresIn, expiresIn) || other.expiresIn == expiresIn));
}

@JsonKey(includeFromJson: false, includeToJson: false)
@override
int get hashCode => Object.hash(runtimeType,isNewUser,socialToken,prefill,accessToken,refreshToken,expiresIn);

@override
String toString() {
  return 'SocialLoginResult(isNewUser: $isNewUser, socialToken: $socialToken, prefill: $prefill, accessToken: $accessToken, refreshToken: $refreshToken, expiresIn: $expiresIn)';
}


}

/// @nodoc
abstract mixin class _$SocialLoginResultCopyWith<$Res> implements $SocialLoginResultCopyWith<$Res> {
  factory _$SocialLoginResultCopyWith(_SocialLoginResult value, $Res Function(_SocialLoginResult) _then) = __$SocialLoginResultCopyWithImpl;
@override @useResult
$Res call({
 bool isNewUser, String? socialToken, SocialPrefill? prefill, String? accessToken, String? refreshToken, int? expiresIn
});


@override $SocialPrefillCopyWith<$Res>? get prefill;

}
/// @nodoc
class __$SocialLoginResultCopyWithImpl<$Res>
    implements _$SocialLoginResultCopyWith<$Res> {
  __$SocialLoginResultCopyWithImpl(this._self, this._then);

  final _SocialLoginResult _self;
  final $Res Function(_SocialLoginResult) _then;

/// Create a copy of SocialLoginResult
/// with the given fields replaced by the non-null parameter values.
@override @pragma('vm:prefer-inline') $Res call({Object? isNewUser = null,Object? socialToken = freezed,Object? prefill = freezed,Object? accessToken = freezed,Object? refreshToken = freezed,Object? expiresIn = freezed,}) {
  return _then(_SocialLoginResult(
isNewUser: null == isNewUser ? _self.isNewUser : isNewUser // ignore: cast_nullable_to_non_nullable
as bool,socialToken: freezed == socialToken ? _self.socialToken : socialToken // ignore: cast_nullable_to_non_nullable
as String?,prefill: freezed == prefill ? _self.prefill : prefill // ignore: cast_nullable_to_non_nullable
as SocialPrefill?,accessToken: freezed == accessToken ? _self.accessToken : accessToken // ignore: cast_nullable_to_non_nullable
as String?,refreshToken: freezed == refreshToken ? _self.refreshToken : refreshToken // ignore: cast_nullable_to_non_nullable
as String?,expiresIn: freezed == expiresIn ? _self.expiresIn : expiresIn // ignore: cast_nullable_to_non_nullable
as int?,
  ));
}

/// Create a copy of SocialLoginResult
/// with the given fields replaced by the non-null parameter values.
@override
@pragma('vm:prefer-inline')
$SocialPrefillCopyWith<$Res>? get prefill {
    if (_self.prefill == null) {
    return null;
  }

  return $SocialPrefillCopyWith<$Res>(_self.prefill!, (value) {
    return _then(_self.copyWith(prefill: value));
  });
}
}


/// @nodoc
mixin _$SocialPrefill {

 String? get provider; String? get email; String? get displayName;
/// Create a copy of SocialPrefill
/// with the given fields replaced by the non-null parameter values.
@JsonKey(includeFromJson: false, includeToJson: false)
@pragma('vm:prefer-inline')
$SocialPrefillCopyWith<SocialPrefill> get copyWith => _$SocialPrefillCopyWithImpl<SocialPrefill>(this as SocialPrefill, _$identity);

  /// Serializes this SocialPrefill to a JSON map.
  Map<String, dynamic> toJson();


@override
bool operator ==(Object other) {
  return identical(this, other) || (other.runtimeType == runtimeType&&other is SocialPrefill&&(identical(other.provider, provider) || other.provider == provider)&&(identical(other.email, email) || other.email == email)&&(identical(other.displayName, displayName) || other.displayName == displayName));
}

@JsonKey(includeFromJson: false, includeToJson: false)
@override
int get hashCode => Object.hash(runtimeType,provider,email,displayName);

@override
String toString() {
  return 'SocialPrefill(provider: $provider, email: $email, displayName: $displayName)';
}


}

/// @nodoc
abstract mixin class $SocialPrefillCopyWith<$Res>  {
  factory $SocialPrefillCopyWith(SocialPrefill value, $Res Function(SocialPrefill) _then) = _$SocialPrefillCopyWithImpl;
@useResult
$Res call({
 String? provider, String? email, String? displayName
});




}
/// @nodoc
class _$SocialPrefillCopyWithImpl<$Res>
    implements $SocialPrefillCopyWith<$Res> {
  _$SocialPrefillCopyWithImpl(this._self, this._then);

  final SocialPrefill _self;
  final $Res Function(SocialPrefill) _then;

/// Create a copy of SocialPrefill
/// with the given fields replaced by the non-null parameter values.
@pragma('vm:prefer-inline') @override $Res call({Object? provider = freezed,Object? email = freezed,Object? displayName = freezed,}) {
  return _then(_self.copyWith(
provider: freezed == provider ? _self.provider : provider // ignore: cast_nullable_to_non_nullable
as String?,email: freezed == email ? _self.email : email // ignore: cast_nullable_to_non_nullable
as String?,displayName: freezed == displayName ? _self.displayName : displayName // ignore: cast_nullable_to_non_nullable
as String?,
  ));
}

}


/// Adds pattern-matching-related methods to [SocialPrefill].
extension SocialPrefillPatterns on SocialPrefill {
/// A variant of `map` that fallback to returning `orElse`.
///
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case final Subclass value:
///     return ...;
///   case _:
///     return orElse();
/// }
/// ```

@optionalTypeArgs TResult maybeMap<TResult extends Object?>(TResult Function( _SocialPrefill value)?  $default,{required TResult orElse(),}){
final _that = this;
switch (_that) {
case _SocialPrefill() when $default != null:
return $default(_that);case _:
  return orElse();

}
}
/// A `switch`-like method, using callbacks.
///
/// Callbacks receives the raw object, upcasted.
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case final Subclass value:
///     return ...;
///   case final Subclass2 value:
///     return ...;
/// }
/// ```

@optionalTypeArgs TResult map<TResult extends Object?>(TResult Function( _SocialPrefill value)  $default,){
final _that = this;
switch (_that) {
case _SocialPrefill():
return $default(_that);case _:
  throw StateError('Unexpected subclass');

}
}
/// A variant of `map` that fallback to returning `null`.
///
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case final Subclass value:
///     return ...;
///   case _:
///     return null;
/// }
/// ```

@optionalTypeArgs TResult? mapOrNull<TResult extends Object?>(TResult? Function( _SocialPrefill value)?  $default,){
final _that = this;
switch (_that) {
case _SocialPrefill() when $default != null:
return $default(_that);case _:
  return null;

}
}
/// A variant of `when` that fallback to an `orElse` callback.
///
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case Subclass(:final field):
///     return ...;
///   case _:
///     return orElse();
/// }
/// ```

@optionalTypeArgs TResult maybeWhen<TResult extends Object?>(TResult Function( String? provider,  String? email,  String? displayName)?  $default,{required TResult orElse(),}) {final _that = this;
switch (_that) {
case _SocialPrefill() when $default != null:
return $default(_that.provider,_that.email,_that.displayName);case _:
  return orElse();

}
}
/// A `switch`-like method, using callbacks.
///
/// As opposed to `map`, this offers destructuring.
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case Subclass(:final field):
///     return ...;
///   case Subclass2(:final field2):
///     return ...;
/// }
/// ```

@optionalTypeArgs TResult when<TResult extends Object?>(TResult Function( String? provider,  String? email,  String? displayName)  $default,) {final _that = this;
switch (_that) {
case _SocialPrefill():
return $default(_that.provider,_that.email,_that.displayName);case _:
  throw StateError('Unexpected subclass');

}
}
/// A variant of `when` that fallback to returning `null`
///
/// It is equivalent to doing:
/// ```dart
/// switch (sealedClass) {
///   case Subclass(:final field):
///     return ...;
///   case _:
///     return null;
/// }
/// ```

@optionalTypeArgs TResult? whenOrNull<TResult extends Object?>(TResult? Function( String? provider,  String? email,  String? displayName)?  $default,) {final _that = this;
switch (_that) {
case _SocialPrefill() when $default != null:
return $default(_that.provider,_that.email,_that.displayName);case _:
  return null;

}
}

}

/// @nodoc
@JsonSerializable()

class _SocialPrefill implements SocialPrefill {
  const _SocialPrefill({this.provider, this.email, this.displayName});
  factory _SocialPrefill.fromJson(Map<String, dynamic> json) => _$SocialPrefillFromJson(json);

@override final  String? provider;
@override final  String? email;
@override final  String? displayName;

/// Create a copy of SocialPrefill
/// with the given fields replaced by the non-null parameter values.
@override @JsonKey(includeFromJson: false, includeToJson: false)
@pragma('vm:prefer-inline')
_$SocialPrefillCopyWith<_SocialPrefill> get copyWith => __$SocialPrefillCopyWithImpl<_SocialPrefill>(this, _$identity);

@override
Map<String, dynamic> toJson() {
  return _$SocialPrefillToJson(this, );
}

@override
bool operator ==(Object other) {
  return identical(this, other) || (other.runtimeType == runtimeType&&other is _SocialPrefill&&(identical(other.provider, provider) || other.provider == provider)&&(identical(other.email, email) || other.email == email)&&(identical(other.displayName, displayName) || other.displayName == displayName));
}

@JsonKey(includeFromJson: false, includeToJson: false)
@override
int get hashCode => Object.hash(runtimeType,provider,email,displayName);

@override
String toString() {
  return 'SocialPrefill(provider: $provider, email: $email, displayName: $displayName)';
}


}

/// @nodoc
abstract mixin class _$SocialPrefillCopyWith<$Res> implements $SocialPrefillCopyWith<$Res> {
  factory _$SocialPrefillCopyWith(_SocialPrefill value, $Res Function(_SocialPrefill) _then) = __$SocialPrefillCopyWithImpl;
@override @useResult
$Res call({
 String? provider, String? email, String? displayName
});




}
/// @nodoc
class __$SocialPrefillCopyWithImpl<$Res>
    implements _$SocialPrefillCopyWith<$Res> {
  __$SocialPrefillCopyWithImpl(this._self, this._then);

  final _SocialPrefill _self;
  final $Res Function(_SocialPrefill) _then;

/// Create a copy of SocialPrefill
/// with the given fields replaced by the non-null parameter values.
@override @pragma('vm:prefer-inline') $Res call({Object? provider = freezed,Object? email = freezed,Object? displayName = freezed,}) {
  return _then(_SocialPrefill(
provider: freezed == provider ? _self.provider : provider // ignore: cast_nullable_to_non_nullable
as String?,email: freezed == email ? _self.email : email // ignore: cast_nullable_to_non_nullable
as String?,displayName: freezed == displayName ? _self.displayName : displayName // ignore: cast_nullable_to_non_nullable
as String?,
  ));
}


}

// dart format on
