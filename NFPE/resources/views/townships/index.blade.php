@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                @if (session('success'))
                        <div class="alert alert-success alert-dismissible fade show mt-2">{{ session('success') }}
                            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                        </div>
                    @endif
                    @if(session('error'))
                        <div class="alert alert-danger alert-dismissible fade show mt-2" role="alert">
                            {{ session('error') }}
                            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                        </div>
                    @endif
                <div class="d-flex justify-content-between align-item-center mt-3">
                    <p class="fw-bold " style="font-size: 20px">@lang('localizationkeys.Townships') ( @lang('localizationkeys.Total')
                     {{ \App\Helpers\NumberHelper::formatByLocale($townships->total())}} @lang('localizationkeys.TotalTownships'))</p>
                </div>
                <div class="mb-2">
                    <form action="{{ route('townships.index') }}" method="GET" class="row g-2 align-items-center"
                        id="filterForm">
                        <!-- Region Filter -->
                        <div class="col-12 col-md-2">
                            <select class="form-select" name="region" id="regionFilter" style="font-size:14px">
                                <option value="">@lang('localizationkeys.AllRegionStates')</option>
                                @foreach($regions as $region)
                                    <option value="{{ $region->id }}" {{ request('region') == $region->id ? 'selected' : '' }}>
                                        {{ $region->region_state_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>

                        <!-- Distinct Filter -->
                        <div class="col-12 col-md-2">
                            <select class="form-select" name="distinct" id="distinctFilter" style="font-size:14px">
                                <option value="">@lang('localizationkeys.AllDistincts')</option>
                                @foreach($distincts as $distinct)
                                    @if(!request('region') || $distinct->regions_state_id == request('region'))
                                        <option value="{{ $distinct->id }}" {{ request('distinct') == $distinct->id ? 'selected' : '' }}>
                                            {{ $distinct->distinct_name }}
                                        </option>
                                    @endif
                                @endforeach
                            </select>
                        </div>

                        <!-- Search -->
                        <div class="col-12 col-md-2 position-relative">
                            <input type="text" name="search" value="{{ request('search') }}" class="my-form-control"
                                placeholder="@lang('localizationkeys.SearchByTownship')">
                            <i class="fa-solid fa-magnifying-glass"
                                style="position:absolute; right:10px; top:50%; transform:translateY(-50%); color:#6c757d;"></i>
                        </div>
                        <div class="col-6 mt-2">
                            @canWrite
                        <a href="{{ route('townships.create') }}" class="btn btn-primary btn-sm normal-btn">
                            @lang('localizationkeys.AddNew')
                        </a>
                        @endcanWrite
                    </div>
                    </form>
                </div>
                <div class="card">
                    <div class="card-body table-responsive">
                    <table class="table table-bordered">
                        <thead style="font-size:14px; background-color: #dbeafe;">
                            <tr>
                                <th>@lang('localizationkeys.No')</th>
                                <th>@lang('localizationkeys.Township')</th>
                                <th>@lang('localizationkeys.Distincts')</th>
                                <th>@lang('localizationkeys.RegionStates')</th>
                                <th>@lang('localizationkeys.Actions')</th>
                            </tr>
                        </thead>
                        <tbody style="font-size:12px;background:transparent">
                            @foreach($townships as $index => $township)
                                <tr>
                                    <td style="text-align: right">{{ \App\Helpers\NumberHelper::formatByLocale($townships->firstItem() + $index) }}</td>
                                    <td>{{ $township->township_name }}</td>
                                    <td>{{ $township->distinct->distinct_name ?? '-' }}</td>
                                    <td>{{ $township->distinct->regionState->region_state_name ?? '-' }}</td>
                                    <td>
                                        @canWrite
                                        <a href="{{ route('townships.edit', $township->id) }}"
                                            class="btn btn-sm btn-outline-primary action-btn">@lang('localizationkeys.Edit')</a>
                                        <form action="{{ route('townships.destroy', $township->id) }}" method="POST"
                                            style="display:inline-block;">
                                            @csrf
                                            @method('DELETE')
                                            <button type="submit" class="btn btn-sm btn-outline-danger action-btn"
                                                onclick="return confirm('Are you sure?')">@lang('localizationkeys.Delete')</button>
                                        </form>
                                        @endcanWrite
                                    </td>
                                </tr>
                            @endforeach
                        </tbody>
                    </table>
                    </div>
                        <div class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center ">
                            
                            {{-- {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($students->links())}} --}}
                            {{ $townships->links() }}
                        </div>
                </div>
            </div>
        </div>
    </div>
    </div>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const form = document.getElementById('filterForm');
            const region = document.getElementById('regionFilter');
            const distinct = document.getElementById('distinctFilter');

            region.addEventListener('change', function () {
                let regionId = this.value;
                distinct.innerHTML = '<option value="">All Distincts</option>';

                if (regionId) {
                    fetch('/distincts/by-region/' + regionId)
                        .then(res => res.json())
                        .then(data => {
                            data.forEach(d => {
                                distinct.innerHTML += `<option value="${d.id}">${d.distinct_name}</option>`;
                            });
                        });
                }

                form.submit();
            });

            distinct.addEventListener('change', () => form.submit());
        });
    </script>
@endsection