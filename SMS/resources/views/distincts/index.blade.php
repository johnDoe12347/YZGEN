@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-3">
                <p class="fw-bold" style="font-size: 20px">@lang('localizationkeys.Distincts')</p>

                @if (session('success'))
                    <div class="alert alert-success">{{ session('success') }}</div>
                @endif
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <div class="d-flex justify-content-end align-items-center">
                        <a href="{{ route('distincts.create') }}" class="btn btn-outline-primary mb-3"> @lang('localizationkeys.AddDistincts')</a>
                    </div>
                        <div class="bg-white card border shadow-sm p-3 mt-3">
                    <div class=" card-body table-responsive">
                            <table class="table ">
                            <tr>
                                <th>#</th>
                                <th>@lang('localizationkeys.DistinctName')</th>
                                <th>@lang('localizationkeys.RegionStates')</th>
                                <th>@lang('localizationkeys.OrderNo')</th>
                                <th>@lang('localizationkeys.Actions')</th>
                            </tr>
                        </thead>
                        <tbody>
                            @foreach ($distincts as $index => $distinct)
                                <tr>
                                    <td>{{ $distincts->firstItem() + $index }}</td>
                                    <td>{{ $distinct->distinct_name }}</td>
                                    <td>{{ $distinct->regionState->region_state_name ?? '-' }}</td>
                                    <td>{{ $distinct->order_no }}</td>
                                    <td>
                                        <a href="{{ route('distincts.edit', $distinct->id) }}"
                                            class="btn btn-sm btn-outline-primary">@lang('localizationkeys.Edit')</a>
                                        <form action="{{ route('distincts.destroy', $distinct->id) }}" method="POST"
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
                        {{ $distincts->links() }}
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection
