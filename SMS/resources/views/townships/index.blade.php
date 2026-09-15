@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <p class="fw-bold" style="font-size: 20px">@lang('localizationkeys.Townships')</p>

                @if(session('success'))
                    <div class="alert alert-success">{{ session('success') }}</div>
                @endif
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                     <div class="d-flex justify-content-end align-items-center">
                        <a href="{{ route('regionstates.index') }}" class="btn btn-outline-primary mb-3 me-3"> @lang('localizationkeys.RegionStatesList')
                        </a>   
                        <a href="{{ route('distincts.index') }}" class="btn btn-outline-primary mb-3 me-3"> @lang('localizationkeys.DistinctsList')
                        </a> 
                        <a href="{{ route('cities.index') }}" class="btn btn-outline-primary mb-3 me-3"> @lang('localizationkeys.CitiesList')
                        </a>                                                                          
                        <a href="{{ route('townships.create') }}" class="btn btn-outline-primary mb-3"> @lang('localizationkeys.AddTownship')
                        </a>
                    </div>
                    <div class="bg-white card border shadow-sm p-3 mt-3">
                    <div class=" card-body table-responsive">
                        <table class="table ">
                        <thead>
                            <tr>
                                <th>#</th>
                                <th>@lang('localizationkeys.Township')</th>
                                <th>@lang('localizationkeys.Distincts')</th>
                                <th>@lang('localizationkeys.RegionStates')</th>
                                <th>@lang('localizationkeys.Actions')</th>
                            </tr>
                        </thead>
                        <tbody>
                            @foreach($townships as $index => $township)
                                <tr>
                                    <td>{{ $townships->firstItem() + $index }}</td>
                                    <td>{{ $township->township_name }}</td>
                                    <td>{{ $township->distinct->distinct_name ?? '-' }}</td>
                                    <td>{{ $township->distinct->regionState->region_state_name ?? '-' }}</td>
                                    <td>
                                        <a href="{{ route('townships.edit', $township->id) }}"
                                            class="btn btn-sm btn-outline-primary">@lang('localizationkeys.Edit')</a>
                                        <form action="{{ route('townships.destroy', $township->id) }}" method="POST"
                                            style="display:inline-block;">
                                            @csrf
                                            @method('DELETE')
                                            <button type="submit" class="btn btn-sm btn-outline-danger"
                                                onclick="return confirm('Are you sure?')">@lang('localizationkeys.Delete')</button>
                                        </form>
                                    </td>
                                </tr>
                            @endforeach
                        </tbody>
                    </table>
                    </div>
                    <div class="mt-3">
                        {{ $townships->links() }}
                </div>
            </div>
        </div>
    </div>
@endsection