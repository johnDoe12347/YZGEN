@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">
                <h2>@lang('localizationkeys.PersonalType')</h2>
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <div class="d-flex justify-content-end align-items-center">
                        <a href="{{ route('personal-types.create') }}" class="btn btn-outline-primary mb-3"><i
                                class="fa-solid fa-plus"></i>@lang('localizationkeys.AddNew')</a>
                    </div>
                    @if(session('success'))
                        <div class="alert alert-success">{{ session('success') }}</div>
                    @endif
                    <div class="bg-white card border shadow-sm p-3 mt-3">
                     <div class=" card-body table-responsive">
                            <table class="table ">
                        <thead>
                            <tr>
                                <th>#</th>
                                <th>@lang('localizationkeys.Name')</th>
                                <th>@lang('localizationkeys.Category')</th>
                                <th>@lang('localizationkeys.Actions')</th>
                            </tr>
                        </thead>
                        <tbody>
                            @foreach($personalTypes as $index => $type)
                                <tr>
                                    <td>{{ $personalTypes->firstItem() + $index }}</td>
                                    <td>{{ $type->personal_type_name }}</td>
                                    <td>{{ $type->personal_type_category }}</td>
                                    <td>
                                        <a href="{{ route('personal-types.edit', $type->id) }}"
                                            class="btn btn-outline-primary btn-sm">@lang('localizationkeys.Edit')</a>
                                        <form action="{{ route('personal-types.destroy', $type->id) }}" method="POST"
                                            style="display:inline;">
                                            @csrf @method('DELETE')
                                            <button class="btn btn-outline-danger btn-sm"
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
                {{ $personalTypes->links() }}
                </div>
            </div>
        </div>
    </div>
@endsection