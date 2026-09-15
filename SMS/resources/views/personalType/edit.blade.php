@extends('layouts.app')

@section('content')
    <div class="container_fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">
                @include('session-messages')
                <h2>@lang('localizationkeys.EditPersonalType')</h2>
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('personal-types.update', $personalType->id) }}" method="POST" class="row">
                        @csrf
                        @method('PUT')

                        <div class="mb-3 col-6">
                            <label>@lang('localizationkeys.Name'):</label>
                            <input type="text" name="personal_type_name" value="{{ $personalType->personal_type_name }}"
                                class="form-control" required>
                        </div>
                        <div class="mb-3 col-6">
                            <label>@lang('localizationkeys.Category'):</label>
                            <select name="personal_type_category" class="form-control form-select" required>
                                <option value="">@lang('localizationkeys.ChooseCategory')</option>
                                <option value="ဉာဏဗလ" {{ $personalType->personal_type_category == 'ဉာဏဗလ' ? 'selected' : '' }}>
                                    @lang('localizationkeys.Intelligence')
                                </option>
                                <option value="စာရိတ္တဗလ" {{ $personalType->personal_type_category == 'စာရိတ္တဗလ' ? 'selected' : '' }}>
                                    @lang('localizationkeys.Morality')</option>
                                <option value="ကာယဗလ" {{ $personalType->personal_type_category == 'ကာယဗလ' ? 'selected' : '' }}>
                                    @lang('localizationkeys.Physical')
                                </option>
                                <option value="မိတ္တဗလ" {{ $personalType->personal_type_category == 'မိတ္တဗလ' ? 'selected' : '' }}>
                                    @lang('localizationkeys.Social')
                                </option>
                            </select>
                        </div>
                        <div>
                            <button class="btn btn-outline-primary">
                            <i class="bi bi-check2"></i>@lang('localizationkeys.Update')</button>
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