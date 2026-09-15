@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <p class="fw-bold mt-3" style="font-size: 20px">@lang('localizationkeys.Cities')</p>

                @if (session('success'))
                    <div class="alert alert-success">{{ session('success') }}</div>
                @endif
                <div class="text-end">
                    <a href="{{ route('cities.create') }}" class="btn btn-primary btn-sm mb-3">
                        <i class="fa-solid fa-plus"></i> @lang('localizationkeys.AddCity')
                    </a>
                </div>
                <div class="card">
                    <div class="card-body table-responsive">
                        <table class="table table-bordered">
                            <thead style="font-size:14px; background-color: #dbeafe;">
                                <tr>
                                    <th>@lang('localizationkeys.No')</th>
                                    <th>@lang('localizationkeys.CityName')</th>
                                    <th>@lang('localizationkeys.Township')</th>
                                    <th>@lang('localizationkeys.Distincts')</th>
                                    <th>@lang('localizationkeys.RegionStates')</th>
                                    <th>@lang('localizationkeys.Actions')</th>
                                </tr>
                            </thead>
                            <tbody style="font-size:12px;background:transparent">
                                @foreach ($cities as $index => $city)
                                    <tr>
                                        <td style="text-align: right">{{ $cities->firstItem() + $index }}</td>
                                        <td>{{ $city->city_name }}</td>
                                        <td>{{ $city->township->township_name ?? '-' }}</td>
                                        <td>{{ $city->township->distinct->distinct_name ?? '-' }}</td>
                                        <td>{{ $city->township->distinct->regionState->region_state_name ?? '-' }}</td>
                                        <td>
                                            <a href="{{ route('cities.edit', $city->id) }}"
                                                class="btn btn-sm btn-outline-primary">
                                                @lang('localizationkeys.Edit')
                                            </a>
                                            <form action="{{ route('cities.destroy', $city->id) }}" method="POST"
                                                class="d-inline">
                                                @csrf
                                                @method('DELETE')
                                                <button type="submit" class="btn btn-sm btn-outline-danger"
                                                    onclick="return confirm('Are you sure?')">
                                                    @lang('localizationkeys.Delete')
                                                </button>
                                            </form>
                                        </td>
                                    </tr>
                                @endforeach
                            </tbody>
                        </table>
                    </div>
                    <div
                        class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center ">
                        <p class="fw-bold"> @lang('localizationkeys.Total')
                            {{ \App\Helpers\NumberHelper::formatByLocale($cities->total())}}
                            @lang('localizationkeys.TotalCities')
                        </p>
                        {{-- {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($students->links())}} --}}
                        {{ $cities->links() }}
                    </div>
                </div>
            </div>
        </div>
@endsection