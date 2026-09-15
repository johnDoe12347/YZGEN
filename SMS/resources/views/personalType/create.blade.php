@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">
                @include('session-messages')
                <h2>@lang('localizationkeys.AddPersonalType')</h2>
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{route('personal-types.store')}}" method="POST" class="row">
                        @csrf
                        <div class="mb-3 col-6">
                            <label>@lang('localizationkeys.Name'):</label>
                            <input type="text" name="personal_type_name" class="form-control" required>
                        </div>
                        <div class="mb-3 col-6">
                            <label>@lang('localizationkeys.Category'):</label>
                            <select name="personal_type_category" class="form-control form-select" required>
                                <option value="">@lang('localizationkeys.ChooseCategory')</option>
                                <option value="ဉာဏဗလ">@lang('localizationkeys.Intelligence')</option>
                                <option value="စာရိတ္တဗလ">@lang('localizationkeys.Morality')</option>
                                <option value="ကာယဗလ">@lang('localizationkeys.Physical')</option>
                                <option value="မိတ္တဗလ">@lang('localizationkeys.Social')</option>
                            </select>
                        </div>
                        <div>
                            <button class="btn btn-outline-primary ">
                                <i class="bi bi-check2"></i>@lang('localizationkeys.Save')</button>
                            <a href="{{ route('personal-types.index') }}">
                            <button type="button"  class=" px-3 btn btn-outline-danger">
                            <i class="fa-solid fa-xmark"></i> @lang('localizationkeys.Cancel')
                            </button>
                        </div>
                    </form> 
                </div>
            </div>
        </div>
    </div>
@endsection