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
                    <p class="fw-bold " style="font-size: 20px">@lang('localizationkeys.Distincts')
                        ( @lang('localizationkeys.Total')
                        {{ \App\Helpers\NumberHelper::formatByLocale($distincts->total())}}
                        @lang('localizationkeys.TotalDistincts'))
                    </p>
                </div>
                
                <div class="mb-2 " style="border-radius: 10px">
                    {{-- Filter Form --}}
                    <form action="{{ route('distincts.index') }}" method="GET" class="row g-2 align-items-center mb-2"
                        id="regionForm">
                        <!-- Region Filter -->
                        <div class="col-6 col-md-2">
                            <select class="form-select" name="region" style="font-size:15px" id="regionFilter">
                                <option value="">@lang('localizationkeys.AllRegionStates')</option>
                                @foreach($regions as $region)
                                    <option value="{{ $region->id }}" {{ request('region') == $region->id ? 'selected' : '' }}>
                                        {{ $region->region_state_name }}
                                    </option>
                                @endforeach
                            </select>
                        </div>
                        <!-- Search -->
                        <div class="col-12 col-md-2 position-relative">
                            <input type="text" name="search" id="distinctSearchInput" value="{{ request('search') }}"
                                class="my-form-control ps-2 w-100" placeholder="@lang('localizationkeys.SerachByDistinct')">
                            <i class="fa-solid fa-magnifying-glass"
                                style="position:absolute; right:10px; top:50%; transform:translateY(-50%); color:#6c757d;"></i>
                        </div>
                        @canWrite
                        <div class="col-6 mt-2">
                            <a href="{{ route('distincts.create') }}" class="btn btn-primary btn-sm normal-btn">
                                @lang('localizationkeys.AddNew')</a>
                        </div>
                        @endcanWrite
                    </form>
                </div>
                <div class="card">
                    <div class="card-body table-responsive">
                        <table class="table table-bordered">
                            <thead style="font-size:14px; background-color: #dbeafe;">
                                <tr>
                                    <th>@lang('localizationkeys.No')</th>
                                    <th>@lang('localizationkeys.DistinctName')</th>
                                    <th>@lang('localizationkeys.RegionStates')</th>
                                    <th>@lang('localizationkeys.Actions')</th>
                                </tr>
                            </thead>
                            <tbody style="font-size:12px;background:transparent">
                                @foreach ($distincts as $index => $distinct)
                                    <tr>
                                        <td style="text-align: right">{{ \App\Helpers\NumberHelper::formatByLocale($distincts->firstItem() + $index) }}</td>
                                        <td>{{ $distinct->distinct_name }}</td>
                                        <td>{{ $distinct->regionState->region_state_name ?? '-' }}</td>
                                        <td>
                                            @canWrite
                                            <a href="{{ route('distincts.edit', $distinct->id) }}"
                                                class="btn btn-sm btn-outline-primary action-btn">@lang('localizationkeys.Edit')</a>
                                            <form action=" {{ route('distincts.destroy', $distinct->id) }}" method="POST"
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
                    <div
                        class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center ">

                        {{-- {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($students->links())}} --}}
                        {{ $distincts->appends(request()->query())->links() }}
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            let form = document.getElementById('regionForm');
            let regionFilter = document.getElementById('regionFilter');
            let searchInput = document.getElementById('distinctSearchInput');

            // Auto-submit when region changes
            regionFilter.addEventListener('change', function () {
                form.submit();
            });

            // Submit when pressing Enter in search
            searchInput.addEventListener('keydown', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    form.submit();
                }
            });
        });
    </script>
@endsection