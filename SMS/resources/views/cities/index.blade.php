@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            
            <div class="col mt-3">
                <p class="fw-bold" style="font-size: 20px">@lang('localizationkeys.Cities')</p>

                @if (session('success'))
                    <div class="alert alert-success">{{ session('success') }}</div>
                @endif
                <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">
                    <div class="d-flex justify-content-end align-items-center">
                        <a href="{{ route('cities.create') }}" class="btn btn-outline-primary mb-3">
                             @lang('localizationkeys.AddCity')
                        </a>
                    </div>
                    <div class="bg-white card border shadow-sm p-3 mt-3">
                    <div class=" card-body table-responsive">
                        <table class="table ">
                            <thead>
                                <tr>
                                    <th>#</th>
                                    <th>@lang('localizationkeys.CityName')</th>
                                    <th>@lang('localizationkeys.Township')</th>
                                    <th>@lang('localizationkeys.Distincts')</th>
                                    <th>@lang('localizationkeys.RegionStates')</th>
                                    <th>@lang('localizationkeys.Actions')</th>
                                </tr>
                            </thead>
                            <tbody>
                                @foreach ($cities as $index => $city)
                                    <tr>
                                        <td>{{ $cities->firstItem() + $index }}</td>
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
                    <div class="mt-3">
                        {{ $cities->links() }}
                    </div>
                </div>
            </div>
        </div>
@endsection