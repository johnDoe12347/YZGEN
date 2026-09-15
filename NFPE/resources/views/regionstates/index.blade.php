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
                <div class="mt-3 " style="border-radius: 10px">
                    <div class="d-flex justify-content-between align-items-center">
                        <p class="fw-bold" style="font-size: 20px">@lang('localizationkeys.RegionStates')
                            ( @lang('localizationkeys.Total')
                            {{ \App\Helpers\NumberHelper::formatByLocale($regions->total())}}
                            @lang('localizationkeys.TotalRegionStates'))
                        </p>
                        @canWrite
                        <a href="{{ route('regionstates.create') }}" class="btn btn-primary btn-sm mb-3 normal-btn">
                            @lang('localizationkeys.AddNew')</a>
                        @endcanWrite
                    </div>
                    
                    <div class="card">
                        <div class="card-body table-responsive">
                            <table class="table table-bordered">
                                <thead style="font-size:14px; background-color: #dbeafe;">
                                    <tr>
                                        <th>@lang('localizationkeys.No')</th>
                                        <th>@lang('localizationkeys.RegionName')</th>
                                        <th>@lang('localizationkeys.OrderNo')</th>
                                        <th>@lang('localizationkeys.Actions')</th>
                                    </tr>
                                </thead>
                                <tbody style="font-size:12px;background:transparent">
                                    @foreach ($regions as $index => $region)
                                        <tr>
                                            <td style="text-align: right">{{ \App\Helpers\NumberHelper::formatByLocale($regions->firstItem() + $index) }}</td>
                                            <td>{{ $region->region_state_name }}</td>
                                            <td>{{ $region->order_no }}</td>
                                            <td>
                                                @canWrite
                                                <a href="{{ route('regionstates.edit', $region->id) }}"
                                                    class="btn btn-sm btn-outline-primary action-btn">@lang('localizationkeys.Edit')</a>
                                                <form action="{{ route('regionstates.destroy', $region->id) }}" method="POST"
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
                            {{ $regions->links() }}
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection