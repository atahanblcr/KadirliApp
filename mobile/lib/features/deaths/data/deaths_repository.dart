import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/network/network.dart';
import '../../../core/utils/utils.dart';
import 'models/death_notice.dart';

/// Vefat ilanı uçları (API_CONTRACT §10).
///
/// Public liste **yalnız `approved`** kayıtları döndürür; istemcinin `?status=`
/// parametresi sunucuda yok sayılır. `POST /v1/deaths` `[A]` kaydı `pending`
/// yazar (moderasyona düşer) ve **yeni kaydın kimliğini** döndürür.
class DeathsRepository {
  DeathsRepository(this._api);

  final ApiClient _api;

  /// Sayfalı liste. [search] merhumun adında arar, [date] tek bir cenaze gününe
  /// süzer (sunucu `funeral_date` gününe bakar).
  Future<PagedResult<DeathNotice>> list({
    int page = 1,
    int limit = 20,
    String? search,
    DateTime? date,
  }) => _api.getPaged(
    '/v1/deaths',
    DeathNotice.fromJson,
    page: page,
    limit: limit,
    query: {
      'search': ?_blankToNull(search),
      'date': ?(date == null ? null : AppDate.isoDay(date)),
    },
  );

  Future<DeathNotice> detail(String id) =>
      _api.getObject('/v1/deaths/$id', DeathNotice.fromJson);


  static String? _blankToNull(String? value) {
    final trimmed = value?.trim();
    return (trimmed == null || trimmed.isEmpty) ? null : trimmed;
  }
}

final deathsRepositoryProvider = Provider<DeathsRepository>(
  (ref) => DeathsRepository(ref.watch(apiClientProvider)),
);
